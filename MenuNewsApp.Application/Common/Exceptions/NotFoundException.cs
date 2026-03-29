using System;

namespace MenuNewsApp.Application.Common.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string name, object key)
            : base($"Không tìm thấy dữ liệu cho '{name}' với khóa định danh: {key}.")
        {
        }
    }
}