using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WinCal.Core.Helpers;

/// <summary>
/// 使用 WPF DrawingVisual 生成带日期数字的系统托盘图标（多分辨率 ICO）
/// </summary>
public static class TrayIconGenerator
{
    /// <summary>
    /// 生成一个带日期数字的多分辨率图标（16/24/32/48/64）
    /// </summary>
    /// <param name="day">日期数字（1~31）</param>
    /// <returns>System.Drawing.Icon 用于托盘显示</returns>
    public static System.Drawing.Icon Generate(int day)
    {
        // (尺寸, 1位数字号, 2位数字号) — 增大字号使数字更醒目
        var resolutions = new List<(int Size, double FontSize1, double FontSize2)>
        {
            (16, 12.0, 15.0),   // 100% DPI 任务栏
            (24, 16.0, 21.0),   // 150% DPI 任务栏
            (32, 22.0, 28.0),   // 200% DPI 任务栏 / 大图标模式
            (48, 30.0, 38.0),   // 高 DPI 显示
            (64, 40.0, 52.0),   // 4K 显示
            (96, 56.0, 72.0),   // 超高 DPI 显示
        };

        var tempPath = Path.Combine(Path.GetTempPath(), $"wincal_icon_{day}_{Guid.NewGuid():N}.ico");
        try
        {
            MultiPngToIco(resolutions.Select(r => RenderIcon(day, r.Size, r.FontSize1, r.FontSize2)).ToList(), tempPath);
            var icon = System.Drawing.Icon.ExtractAssociatedIcon(tempPath);
            if (icon == null) throw new InvalidOperationException("Failed to extract icon from temp file.");
            var result = new System.Drawing.Icon(icon, icon.Size);
            icon.Dispose();
            return result;
        }
        finally
        {
            try { File.Delete(tempPath); } catch { }
        }
    }

    private static byte[] RenderIcon(int day, int size, double fontSize1, double fontSize2)
    {
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            // 圆形背景 — freeze 减少未托管资源占用
            var bgBrush = new SolidColorBrush(Color.FromRgb(20, 20, 20));
            bgBrush.Freeze();
            context.DrawEllipse(bgBrush, null, new Point(size / 2, size / 2), size / 2 - 1, size / 2 - 1);

            // 日期数字 — 白色加粗，居中
            string text = day.ToString();
            double fontSize = text.Length > 1 ? fontSize2 : fontSize1;
            var format = new FormattedText(
                text,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal),
                fontSize,
                Brushes.White,
                96.0
            );

            double x = (size - format.Width) / 2;
            double y = (size - format.Height) / 2;
            context.DrawText(format, new Point(x, y));
        }

        var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);

        var stream = new MemoryStream();
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        encoder.Save(stream);
        return stream.ToArray();
    }

    /// <summary>
    /// 将多分辨率 PNG 字节数组转换为多图标 ICO 文件
    /// </summary>
    private static void MultiPngToIco(List<byte[]> pngList, string icoPath)
    {
        using var fs = new FileStream(icoPath, FileMode.Create, FileAccess.Write);
        using var bw = new BinaryWriter(fs);

        // ICO header
        bw.Write((short)0);           // reserved
        bw.Write((short)1);           // type: 1 = icon
        bw.Write((short)pngList.Count); // count

        int offset = 6 + 16 * pngList.Count; // header + directory entries

        // 先写入目录条目
        var entries = new List<(byte Width, byte Height, int Size, int Offset)>();
        foreach (var png in pngList)
        {
            int w, h;
            try
            {
                w = (png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19];
                h = (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23];
            }
            catch
            {
                w = 32; h = 32;
            }

            entries.Add((
                (byte)(w == 256 ? 0 : w),
                (byte)(h == 256 ? 0 : h),
                png.Length,
                offset
            ));
            offset += png.Length;
        }

        foreach (var e in entries)
        {
            bw.Write(e.Width);
            bw.Write(e.Height);
            bw.Write((byte)0);    // color count
            bw.Write((byte)0);    // reserved
            bw.Write((short)1);   // color planes
            bw.Write((short)32);  // bits per pixel
            bw.Write(e.Size);
            bw.Write(e.Offset);
        }

        // 写入 PNG 数据
        foreach (var png in pngList)
        {
            bw.Write(png);
        }
    }
}
