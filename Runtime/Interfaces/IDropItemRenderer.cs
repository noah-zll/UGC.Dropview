using System.Collections.Generic;
using UnityEngine;

namespace UGC.Dropview
{
    public interface IDropItemRenderer
    {
        DropItemBase CreateItem(DropItemData data, Transform parent);
        void UpdateItem(DropItemBase item, DropItemData data);
    }

    /// <summary>
    /// 可选的选项高度测量接口：由渲染器实现时，Dropview 会使用其返回值作为选项高度。
    /// </summary>
    public interface IDropItemHeightMeasurer
    {
        float MeasureHeight(DropItemBase item, DropItemData data, float width);
    }
}
