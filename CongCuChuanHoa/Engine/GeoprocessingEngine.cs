using System;
using System.Collections.Generic;
using ESRI.ArcGIS.Geoprocessor;
using ESRI.ArcGIS.DataManagementTools;
using ESRI.ArcGIS.AnalysisTools;
using ESRI.ArcGIS.EditingTools;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geoprocessing;
using ESRI.ArcGIS.esriSystem; // Bắt buộc để sử dụng IVariantArray và VarArray
using CongCuChuanHoa.Models;

namespace CongCuChuanHoa.Engine
{
    public class GeoprocessingEngine
    {
        private Geoprocessor _gp;

        public GeoprocessingEngine()
        {
            _gp = new Geoprocessor();
            _gp.OverwriteOutput = true;
            _gp.AddOutputsToMap = false;
        }

        public void RunRules(List<RuleConfig> rules, IWorkspace workspace, Action<string> updateProgress)
        {
            _gp.SetEnvironmentValue("workspace", workspace.PathName);

            int ruleKey = 0;
            foreach (var rule in rules)
            {
                int currentKey = ruleKey++;

                updateProgress?.Invoke($"[{currentKey + 1}/{rules.Count}] Đang xử lý: {rule.TenLuat}...");

                if (rule.Action == "Check_Logic" || rule.Action == "Topology_Erase" || string.IsNullOrEmpty(rule.Action))
                {
                    continue;
                }

                string sourceLyr = rule.LopNguon;
                string target1Lyr = rule.LopDich_1;
                string target2Lyr = rule.LopDich_2;

                try
                {
                    // 1. TIỀN XỬ LÝ LỌC DỮ LIỆU
                    if (!string.IsNullOrEmpty(rule.DieuKienNguon))
                    {
                        sourceLyr = $"{rule.LopNguon}_temp_src_{currentKey}";
                        MakeFeatureLayer makeSrcLayer = new MakeFeatureLayer
                        {
                            in_features = rule.LopNguon,
                            out_layer = sourceLyr,
                            where_clause = rule.DieuKienNguon
                        };
                        _gp.Execute(makeSrcLayer, null);
                    }

                    if (!string.IsNullOrEmpty(rule.DieuKienDich_1))
                    {
                        target1Lyr = $"{rule.LopDich_1}_temp_tar1_{currentKey}";
                        MakeFeatureLayer makeTarLayer = new MakeFeatureLayer
                        {
                            in_features = rule.LopDich_1,
                            out_layer = target1Lyr,
                            where_clause = rule.DieuKienDich_1
                        };
                        _gp.Execute(makeTarLayer, null);
                    }

                    // 2. THỰC THI (Dùng IVariantArray và truyền ref object vào AddRow)
                    switch (rule.Action)
                    {
                        case "Snap":
                            Snap snapTool = new Snap();
                            snapTool.in_features = sourceLyr;

                            IGpValueTableObject vtSnap = new GpValueTableObject();
                            vtSnap.SetColumns(3);

                            IVariantArray snapRow = new VarArray();
                            snapRow.Add(target1Lyr);
                            snapRow.Add("EDGE");
                            snapRow.Add(rule.DungSai);
                            object refSnapRow = snapRow;
                            vtSnap.AddRow(ref refSnapRow);

                            snapTool.snap_environment = vtSnap;
                            _gp.Execute(snapTool, null);
                            break;

                        case "Integrate":
                            Integrate integrateTool = new Integrate();
                            int rankSrc = string.IsNullOrEmpty(rule.Rank_Nguon) ? 1 : int.Parse(rule.Rank_Nguon);
                            int rankTar = string.IsNullOrEmpty(rule.Rank_Dich) ? 1 : int.Parse(rule.Rank_Dich);

                            IGpValueTableObject vtInt = new GpValueTableObject();
                            vtInt.SetColumns(2);

                            IVariantArray intRow1 = new VarArray();
                            intRow1.Add(sourceLyr);
                            intRow1.Add(rankSrc);
                            object refIntRow1 = intRow1;
                            vtInt.AddRow(ref refIntRow1);

                            IVariantArray intRow2 = new VarArray();
                            intRow2.Add(target1Lyr);
                            intRow2.Add(rankTar);
                            object refIntRow2 = intRow2;
                            vtInt.AddRow(ref refIntRow2);

                            integrateTool.in_features = vtInt;
                            integrateTool.cluster_tolerance = rule.DungSai;
                            _gp.Execute(integrateTool, null);
                            break;

                        case "Intersect_Snap":
                            string tempIntersect = $"in_memory\\temp_intersect_{currentKey}";
                            Intersect intersectTool = new Intersect();

                            IGpValueTableObject vtIsc = new GpValueTableObject();
                            vtIsc.SetColumns(1);

                            IVariantArray iscRow1 = new VarArray();
                            iscRow1.Add(target1Lyr);
                            object refIscRow1 = iscRow1;
                            vtIsc.AddRow(ref refIscRow1);

                            IVariantArray iscRow2 = new VarArray();
                            iscRow2.Add(target2Lyr);
                            object refIscRow2 = iscRow2;
                            vtIsc.AddRow(ref refIscRow2);

                            intersectTool.in_features = vtIsc;
                            intersectTool.out_feature_class = tempIntersect;
                            intersectTool.output_type = "POINT";
                            _gp.Execute(intersectTool, null);

                            Snap snapIntersect = new Snap();
                            snapIntersect.in_features = sourceLyr;

                            IGpValueTableObject vtSnapIsc = new GpValueTableObject();
                            vtSnapIsc.SetColumns(3);

                            IVariantArray snapIscRow = new VarArray();
                            snapIscRow.Add(tempIntersect);
                            snapIscRow.Add("VERTEX");
                            snapIscRow.Add(rule.DungSai);
                            object refSnapIscRow = snapIscRow;
                            vtSnapIsc.AddRow(ref refSnapIscRow);

                            snapIntersect.snap_environment = vtSnapIsc;
                            _gp.Execute(snapIntersect, null);

                            Delete deleteTemp = new Delete { in_data = tempIntersect };
                            _gp.Execute(deleteTemp, null);
                            break;

                        case "Split_Line":
                            string outSplitClass = $"{rule.LopNguon}_SplitResult_{currentKey}";
                            SplitLineAtPoint splitTool = new SplitLineAtPoint();
                            splitTool.in_features = sourceLyr;
                            splitTool.point_features = target1Lyr;
                            splitTool.out_feature_class = outSplitClass;
                            splitTool.search_radius = rule.DungSai;
                            _gp.Execute(splitTool, null);
                            break;
                        case "Keep_Highest_Rank_Line":
                            // Logic: Tỉnh (doiTuong=1) xóa Huyện(2), Tỉnh & Huyện xóa Xã(3) [Theo KHUNG25K.XML]
                            string lyrTinh = $"in_memory\\lyr_tinh_{currentKey}";
                            string lyrHuyen = $"in_memory\\lyr_huyen_{currentKey}";
                            string lyrXa = $"in_memory\\lyr_xa_{currentKey}";

                            _gp.Execute(new Select { in_features = rule.LopNguon, out_feature_class = lyrTinh, where_clause = "doiTuong = 1" }, null);
                            _gp.Execute(new Select { in_features = rule.LopNguon, out_feature_class = lyrHuyen, where_clause = "doiTuong = 2" }, null);
                            _gp.Execute(new Select { in_features = rule.LopNguon, out_feature_class = lyrXa, where_clause = "doiTuong = 3" }, null);

                            string huyenErased = $"in_memory\\huyen_erased_{currentKey}";
                            _gp.Execute(new Erase { in_features = lyrHuyen, erase_features = lyrTinh, out_feature_class = huyenErased }, null);

                            string xaErased1 = $"in_memory\\xa_erased1_{currentKey}";
                            _gp.Execute(new Erase { in_features = lyrXa, erase_features = lyrTinh, out_feature_class = xaErased1 }, null);

                            string xaErasedFinal = $"in_memory\\xa_erased_final_{currentKey}";
                            _gp.Execute(new Erase { in_features = xaErased1, erase_features = huyenErased, out_feature_class = xaErasedFinal }, null);

                            // Xóa toàn bộ layer gốc và Append lại kết quả đã lọc
                            _gp.Execute(new DeleteFeatures { in_features = rule.LopNguon }, null);

                            Append appDG = new Append();
                            IGpValueTableObject vtAppDG = new GpValueTableObject();
                            vtAppDG.SetColumns(1);

                            IVariantArray rowTinh = new ESRI.ArcGIS.esriSystem.VarArray();
                            rowTinh.Add(lyrTinh);
                            object refRowTinh = rowTinh;
                            vtAppDG.AddRow(ref refRowTinh);

                            IVariantArray rowHuyen = new ESRI.ArcGIS.esriSystem.VarArray();
                            rowHuyen.Add(huyenErased);
                            object refRowHuyen = rowHuyen;
                            vtAppDG.AddRow(ref refRowHuyen);

                            IVariantArray rowXa = new ESRI.ArcGIS.esriSystem.VarArray();
                            rowXa.Add(xaErasedFinal);
                            object refRowXa = rowXa;
                            vtAppDG.AddRow(ref refRowXa);

                            appDG.inputs = vtAppDG;
                            appDG.target = rule.LopNguon;
                            appDG.schema_type = "NO_TEST";
                            _gp.Execute(appDG, null);

                            // Dọn rác
                            _gp.Execute(new Delete { in_data = lyrTinh }, null);
                            _gp.Execute(new Delete { in_data = lyrHuyen }, null);
                            _gp.Execute(new Delete { in_data = lyrXa }, null);
                            _gp.Execute(new Delete { in_data = huyenErased }, null);
                            _gp.Execute(new Delete { in_data = xaErased1 }, null);
                            _gp.Execute(new Delete { in_data = xaErasedFinal }, null);
                            break;

                        case "Erase_Overlap":
                            // sourceLyr đã được lọc từ Excel (Chỉ chứa các vùng cho phép có cây)
                            string tempSource = $"in_memory\\temp_erase_src_{currentKey}";
                            _gp.Execute(new CopyFeatures { in_features = sourceLyr, out_feature_class = tempSource }, null);

                            string[] targets = target1Lyr.Split(';');
                            int targetIndex = 0;
                            foreach (string target in targets)
                            {
                                string tarLayer = target.Trim();
                                if (string.IsNullOrEmpty(tarLayer)) continue;

                                string tempResult = $"in_memory\\temp_erase_res_{currentKey}_{targetIndex}";
                                Erase eraseTool = new Erase
                                {
                                    in_features = tempSource,
                                    erase_features = tarLayer,
                                    out_feature_class = tempResult
                                };
                                _gp.Execute(eraseTool, null);

                                _gp.Execute(new Delete { in_data = tempSource }, null);
                                _gp.Execute(new CopyFeatures { in_features = tempResult, out_feature_class = tempSource }, null);
                                _gp.Execute(new Delete { in_data = tempResult }, null);
                                targetIndex++;
                            }

                            // Xóa các đối tượng đang nằm trong phạm vi Query của lớp gốc
                            _gp.Execute(new DeleteFeatures { in_features = sourceLyr }, null);

                            // Nạp lại dữ liệu đã bị khoét (Erase) vào lớp gốc
                            Append appendErase = new Append();
                            IGpValueTableObject vtAppendErase = new GpValueTableObject();
                            vtAppendErase.SetColumns(1);
                            IVariantArray appendEraseRow = new ESRI.ArcGIS.esriSystem.VarArray();
                            appendEraseRow.Add(tempSource);
                            object refAppendEraseRow = appendEraseRow;
                            vtAppendErase.AddRow(ref refAppendEraseRow);

                            appendErase.inputs = vtAppendErase;
                            appendErase.target = rule.LopNguon;
                            appendErase.schema_type = "NO_TEST";
                            _gp.Execute(appendErase, null);

                            _gp.Execute(new Delete { in_data = tempSource }, null);
                            break;

                        case "Check_NuocMat_ThuyVan":
                            // sourceLyr đã được lọc từ Excel (Chỉ chứa các vùng nước mặt)
                            string tempThuyVan = $"in_memory\\temp_thuyvan_{currentKey}";
                            string[] tvTargets = target1Lyr.Split(';');

                            // Gộp tất cả các lớp thủy văn thành 1 lớp để dễ đối chiếu
                            Merge mergeTV = new Merge();
                            IGpValueTableObject vtMerge = new GpValueTableObject();
                            vtMerge.SetColumns(1);
                            foreach (string tvLayer in tvTargets)
                            {
                                if (string.IsNullOrEmpty(tvLayer.Trim())) continue;
                                IVariantArray mRow = new ESRI.ArcGIS.esriSystem.VarArray();
                                mRow.Add(tvLayer.Trim());
                                object refMRow = mRow;
                                vtMerge.AddRow(ref refMRow);
                            }
                            mergeTV.inputs = vtMerge;
                            mergeTV.output = tempThuyVan;
                            _gp.Execute(mergeTV, null);

                            // Lọc ra các vùng nước mặt KHÔNG nằm trong (INVERT) bất kỳ vùng thủy văn nào
                            SelectLayerByLocation selectTool = new SelectLayerByLocation();
                            selectTool.in_layer = sourceLyr;
                            selectTool.overlap_type = "WITHIN";
                            selectTool.select_features = tempThuyVan;
                            selectTool.invert_spatial_relationship = "INVERT";
                            _gp.Execute(selectTool, null);

                            // Đếm số lượng đối tượng vi phạm để ghi Log Text
                            GetCount countTool = new GetCount { in_rows = sourceLyr };
                            IGeoProcessorResult countRes = _gp.Execute(countTool, null) as IGeoProcessorResult;
                            int errorCount = int.Parse(countRes.ReturnValue);

                            if (errorCount > 0)
                            {
                                updateProgress?.Invoke($"[CẢNH BÁO] {rule.TenLuat}: Phát hiện {errorCount} vùng nước mặt không nằm trong các lớp Thủy văn tương ứng!");
                            }

                            _gp.Execute(new Delete { in_data = tempThuyVan }, null);
                            break;
                    }

                    // 3. DỌN DẸP LỚP TẠM
                    if (!string.IsNullOrEmpty(rule.DieuKienNguon))
                    {
                        Delete delSrc = new Delete { in_data = sourceLyr };
                        _gp.Execute(delSrc, null);
                    }

                    if (!string.IsNullOrEmpty(rule.DieuKienDich_1))
                    {
                        Delete delTar = new Delete { in_data = target1Lyr };
                        _gp.Execute(delTar, null);
                    }
                }
                catch (Exception ex)
                {
                    string gpMessages = GetGeoprocessorMessages(_gp);
                    updateProgress?.Invoke($"[LỖI] {rule.TenLuat}: {ex.Message} | {gpMessages}");
                }
            }
        }

        private string GetGeoprocessorMessages(Geoprocessor gp)
        {
            string messages = "";
            if (gp.MessageCount > 0)
            {
                int msgKey = 0;
                for (int i = 0; i < gp.MessageCount; i++)
                {
                    int currentMsgKey = msgKey++;
                    messages += gp.GetMessage(i) + " ";
                }
            }
            return messages;
        }
    }
}