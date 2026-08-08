using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CongCuChuanHoa.Models
{
    public class RuleConfig
    {
        public string NhomLuat { get; set; }
        public string TenLuat { get; set; }
        public string Action { get; set; }
        public string LopNguon { get; set; }
        public string DieuKienNguon { get; set; }
        public string LopDich_1 { get; set; }
        public string DieuKienDich_1 { get; set; }
        public string LopDich_2 { get; set; }
        public string DungSai { get; set; }
        public string Rank_Nguon { get; set; }
        public string Rank_Dich { get; set; }

        // Thuộc tính phụ trợ cho giao diện UI
        public bool IsSelected { get; set; }
    }
}
