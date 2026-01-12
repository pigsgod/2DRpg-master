#region

using System;

#endregion

/// <summary>
///     跳过序列化的标签
/// </summary>

namespace XiaoBei {

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
    public sealed class JsonIgnore : Attribute { }

}