using Microsoft.AspNetCore.Mvc.ModelBinding;
using Sqids;
using SquidsApi.Exceptions;

namespace SquidsApi.SqidExtensions;

/// <summary>
/// Model binder for parameters marked with [FromSqid] attribute, to automatically decode the Sqid string into an integer ID.
/// </summary>
public class SqidBindModel: IModelBinder
{
    private readonly SqidsEncoder<int> _sqids;

    public SqidBindModel(SqidsEncoder<int> sqids)
    {
        _sqids = sqids;
    }

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var modelType = bindingContext.ModelType;
        var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

        // Nếu không truyền tham số trên URL/Query
        if (valueProviderResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);

        // TRƯỜNG HỢP 1: Kiểu danh sách (List<int>, IEnumerable<int>, int[])
        if (modelType == typeof(List<int>) || modelType == typeof(IEnumerable<int>) || modelType == typeof(int[]))
        {
            var decodedList = new List<int>();

            // Hỗ trợ cả ?tagIds=abc&tagIds=xyz VÀ ?tagIds=abc,xyz
            var rawValues = valueProviderResult.Values
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .SelectMany(v => v!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

            foreach (var hash in rawValues)
            {
                if (TryDecodeStrict(hash, out var id))
                {
                    decodedList.Add(id);
                }
                else
                {
                    throw new InvalidSqidException($"ID '{hash}' không hợp lệ.");
                    //bindingContext.ModelState.AddModelError(bindingContext.ModelName, $"ID '{hash}' không hợp lệ.");
                    //return Task.CompletedTask;
                }
            }

            object result = modelType == typeof(int[]) ? decodedList.ToArray() : decodedList;
            bindingContext.Result = ModelBindingResult.Success(result);
            return Task.CompletedTask;
        }

        // TRƯỜNG HỢP 2: Kiểu đơn (int hoặc int?)
        var singleHash = valueProviderResult.FirstValue;
        if (string.IsNullOrWhiteSpace(singleHash))
        {
            if (modelType == typeof(int?))
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            return Task.CompletedTask;
        }

        if (TryDecodeStrict(singleHash, out var singleId))
        {
            bindingContext.Result = ModelBindingResult.Success(singleId);
        }
        else
        {
            throw new InvalidSqidException($"ID '{singleHash}' không hợp lệ.");
        }

        return Task.CompletedTask;
    }

    // Hàm giải mã kèm kiểm tra tính hợp lệ (Canonical check)
    private bool TryDecodeStrict(string hash, out int id)
    {
        id = 0;
        var decoded = _sqids.Decode(hash);
        if (decoded.Count == 1 && _sqids.Encode(decoded[0]) == hash)
        {
            id = decoded[0];
            return true;
        }
        return false;
    }
}
