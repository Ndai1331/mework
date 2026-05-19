using Bnn.SignLib;
using Bnnsoft.Sdk;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SignClass
{
    public class GraphicCreator : IGraphicCreator
    {
        static Stream ToStream(byte[] bytes)
        {
            return new MemoryStream(bytes)
            {
                Position = 0
            };
        }
        public byte[] CreateGraphic(string nguoiky, string chucvu, string ngayky, byte[] chuky, byte[] condau, int width = 433, int height = 250, int x1 = 10, int x2 = 140, int linebreak = 38)
        {
            byte[] layout = null;

            var xcondau = 2;
            var ycondau = 20;
            var xchuky = 0;
            var ychuky = 0;
            var ynguoiky = 0;
            var xnguoiky = 0;
            var daichuky = 160;
            var caochuky = 100;

            if (condau != null)
            {
                layout = File.ReadAllBytes("image/layout.png");
                width = 433;
                height = 250;
                linebreak = 38;
            }
            else
            {
                layout = File.ReadAllBytes("image/layout2.png");
                width = 433;
                height = 250;
                linebreak = 38;
            }
            var info = new SKImageInfo(width, height);
            using (var surface = SKSurface.Create(info))
            {
                var canvas = surface.Canvas;
                canvas.Clear(SKColors.White);


                // load the embedded resource stream
                using (var stream = new SKManagedStream(new MemoryStream(layout)))
                using (var codec = SKCodec.Create(stream))
                using (var bitmap = new SKBitmap(info.Width, info.Height, info.ColorType, info.IsOpaque ? SKAlphaType.Opaque : SKAlphaType.Premul))
                {
                    var result = codec.GetPixels(bitmap.Info, bitmap.GetPixels());
                    if (result == SKCodecResult.Success || result == SKCodecResult.IncompleteInput)
                    {
                        canvas.DrawBitmap(bitmap, 0, 0);
                    }
                }
                if (condau != null)
                {
                    using (var magstream = ToStream(condau))
                    using (var stream = new SKManagedStream(magstream))
                    using (var bitmap = SKBitmap.Decode(stream))
                    using (var annotationCanvas = new SKCanvas(bitmap))
                    using (var paint2 = new SKPaint())
                    {
                        var bmpRect = SKRectI.Create(200, 200).AspectFit(bitmap.Info.Size);
                        using (var resized = new SKBitmap(bmpRect.Width, bmpRect.Height))
                        {
                            bitmap.Resize(resized, SKBitmapResizeMethod.Mitchell);

                            paint2.StrokeWidth = 3;
                            paint2.IsStroke = true;
                            paint2.Color = SKColor.Parse("0d0d0d");
                            paint2.Style = SKPaintStyle.Stroke;
                            canvas.DrawBitmap(resized, xcondau, ycondau, paint2);
                            xchuky = xcondau + resized.Width;
                            ychuky = ycondau;
                        }
                    }
                }
                else
                {
                    xchuky = 50;
                    ychuky = 20;
                }
                if (chuky != null)
                {
                    using (var magstream = ToStream(chuky))
                    using (var stream = new SKManagedStream(magstream))
                    using (var bitmap = SKBitmap.Decode(stream))
                    using (var annotationCanvas = new SKCanvas(bitmap))
                    using (var paint2 = new SKPaint())
                    {
                        var bmpRect = SKRectI.Create(daichuky, caochuky).AspectFit(bitmap.Info.Size);
                        using (var resized = new SKBitmap(bmpRect.Width, bmpRect.Height))
                        {
                            bitmap.Resize(resized, SKBitmapResizeMethod.Mitchell);
                            //resized.ClearToTransparent();
                            paint2.StrokeWidth = 3;
                            paint2.IsStroke = true;
                            paint2.Color = SKColor.Parse("0d0d0d");
                            paint2.Style = SKPaintStyle.Stroke;
                            canvas.DrawBitmap(resized, xchuky, ychuky, paint2);
                            xnguoiky = xchuky - 50;
                            ynguoiky = ychuky + resized.Height + 20;
                        }
                    }
                }
                using (var paintKey = new SKPaint())
                using (var paintValue = new SKPaint())
                {
                    //style for key
                    paintKey.IsAntialias = true;
                    paintKey.TextSize = 20;
                    paintKey.Typeface = SKTypeface.FromFamilyName("Arial");
                    paintKey.Color = SKColors.Black;
                    paintKey.Style = SKPaintStyle.Fill;
                    paintKey.TextAlign = SKTextAlign.Left;
                    //paintKey.IsStroke = true;

                    //style for value
                    paintValue.IsAntialias = true;
                    paintValue.TextSize = 20;
                    paintValue.Typeface = SKTypeface.FromFamilyName("Arial", SKTypefaceStyle.Bold);
                    paintValue.Color = SKColors.Black;
                    paintValue.Style = SKPaintStyle.Fill;
                    paintValue.TextAlign = SKTextAlign.Left;

                    //foreach (var line in lines)
                    {
                        if (!string.IsNullOrEmpty(nguoiky))
                        {
                            //if (!string.IsNullOrEmpty(chucvu))
                            //{
                            //    nguoiky = chucvu + " " + nguoiky;
                            //}
                            if (condau != null)
                            {
                                float textlen1 = paintValue.MeasureText(nguoiky);
                                float textlen2 = paintKey.MeasureText("Ngày ký:") + paintValue.MeasureText(ngayky) + 30;
                                float textlen = textlen2 > textlen1 ? textlen2 : textlen1;
                                while (textlen > width)
                                {
                                    paintValue.TextSize = paintValue.TextSize - 1;
                                    paintKey.TextSize = paintValue.TextSize;
                                    textlen1 = paintValue.MeasureText(nguoiky);
                                    textlen2 = paintKey.MeasureText("Ngày ký:") + paintValue.MeasureText(ngayky) + 30;
                                    textlen = textlen2 > textlen1 ? textlen2 : textlen1;
                                }
                                xnguoiky = (int)((width - textlen));
                            }
                            else
                            {
                                float textlen1 = paintValue.MeasureText(nguoiky);
                                float textlen2 = paintKey.MeasureText("Ngày ký:") + paintValue.MeasureText(ngayky) + 30;
                                float textlen = textlen2 > textlen1 ? textlen2 : textlen1;
                                while (textlen > width)
                                {
                                    paintValue.TextSize = paintValue.TextSize - 1;
                                    paintKey.TextSize = paintValue.TextSize;
                                    textlen1 = paintValue.MeasureText(nguoiky);
                                    textlen2 = paintKey.MeasureText("Ngày ký:") + paintValue.MeasureText(ngayky) + 30;
                                    textlen = textlen2 > textlen1 ? textlen2 : textlen1;
                                }
                                xnguoiky = (int)((width - textlen) / 2);
                            }
                            canvas.DrawText(nguoiky, new SKPoint(xnguoiky, ynguoiky), paintValue);

                            ynguoiky += linebreak;
                        }

                        canvas.DrawText("Ngày ký:", new SKPoint(xnguoiky, ynguoiky), paintKey);
                        canvas.DrawText(ngayky, new SKPoint(xnguoiky + 100, ynguoiky), paintValue);
                        ynguoiky += linebreak;
                    }
                }

                // save the file
                using (var image = surface.Snapshot())
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))

                    return data.ToArray();

            }
        }
    }
}
