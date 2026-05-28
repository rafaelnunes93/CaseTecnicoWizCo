using System.Diagnostics.CodeAnalysis;

namespace WizCo.Application.Common
{
    [ExcludeFromCodeCoverage]
    public class SuccessResponse<T>
    {
        public bool Success { get; set; } = true;
        public T Data { get; set; } = default!;
        public object? Error { get; set; } = null;
    }
}