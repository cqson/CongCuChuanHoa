using System;
using System.Windows.Forms;

namespace CongCuChuanHoa
{
    public class ChuanHoaKhongGian : ESRI.ArcGIS.Desktop.AddIns.Button
    {
        public ChuanHoaKhongGian()
        {
        }

        protected override void OnClick()
        {
            UI.frmChuanHoa form = new UI.frmChuanHoa();

            // Lấy Handle (cửa sổ) của ứng dụng ArcMap hiện tại
            IntPtr arcmapHandle = new IntPtr(ArcMap.Application.hWnd);
            ArcMapWindowWrapper arcMapWindow = new ArcMapWindowWrapper(arcmapHandle);

            // MỞ MODELESS: Dùng Show() thay vì ShowDialog()
            // Truyền arcMapWindow vào để Form luôn nổi trên ArcMap nhưng KHÔNG khóa ArcMap
            form.Show(arcMapWindow);
        }

        protected override void OnUpdate()
        {
            Enabled = ArcMap.Application != null;
        }
    }

    // Class hỗ trợ để WinForms nhận diện cửa sổ ArcMap làm cửa sổ cha
    public class ArcMapWindowWrapper : IWin32Window
    {
        private IntPtr _hwnd;
        public ArcMapWindowWrapper(IntPtr handle)
        {
            _hwnd = handle;
        }
        public IntPtr Handle
        {
            get { return _hwnd; }
        }
    }
}