using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Specifications
{
    public class BaseInputPaging
    {
        private const int MaxPageSize = 70;
        private int _pageSize = 10;

        /// <summary>
        /// Trang hiện tại (mặc định là 1)
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// Số item mỗi trang (tối đa 70)
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
    }
}
