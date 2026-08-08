using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcelDataReader;
using CongCuChuanHoa.Models;

namespace CongCuChuanHoa.Utilities
{
    public class ExcelReader
    {
        public List<RuleConfig> LoadRulesFromExcel(string filePath)
        {
            List<RuleConfig> rules = new List<RuleConfig>();

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Không tìm thấy file cấu hình!", filePath);

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                // Auto-detect format dựa trên extension
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true // Sử dụng dòng đầu tiên làm Header
                        }
                    });

                    DataTable table = result.Tables[0];
                    int rowKey = 0; // Khởi tạo key cho khối lặp duyệt các dòng

                    foreach (DataRow row in table.Rows)
                    {
                        int currentKey = rowKey++; // Sử dụng key trong khối lặp

                        try
                        {
                            // Đảm bảo không đọc các dòng trống hoàn toàn
                            if (string.IsNullOrWhiteSpace(row["NhomLuat"]?.ToString()))
                                continue;

                            RuleConfig rule = new RuleConfig
                            {
                                NhomLuat = row["NhomLuat"]?.ToString().Trim(),
                                TenLuat = row["TenLuat"]?.ToString().Trim(),
                                Action = row["Action"]?.ToString().Trim(),
                                LopNguon = row["LopNguon"]?.ToString().Trim(),
                                DieuKienNguon = row["DieuKienNguon"]?.ToString().Trim(),
                                LopDich_1 = row["LopDich_1"]?.ToString().Trim(),
                                DieuKienDich_1 = row["DieuKienDich_1"]?.ToString().Trim(),
                                LopDich_2 = row["LopDich_2"]?.ToString().Trim(),
                                DungSai = row["DungSai"]?.ToString().Trim(),
                                Rank_Nguon = row["Rank_Nguon"]?.ToString().Trim(),
                                Rank_Dich = row["Rank_Dich"]?.ToString().Trim(),
                                IsSelected = true // Mặc định khi load lên sẽ được tick chọn
                            };

                            rules.Add(rule);
                        }
                        catch (Exception ex)
                        {
                            // Ghi nhận lỗi nhưng không làm sập tiến trình đọc của các dòng khác
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi đọc dòng thứ {currentKey}: {ex.Message}");
                        }
                    }
                }
            }

            return rules;
        }
    }
}
