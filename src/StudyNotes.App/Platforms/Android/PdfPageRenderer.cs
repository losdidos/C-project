using Android.Graphics;
using Android.Graphics.Pdf;
using Android.OS;

namespace StudyNotes.App.Services;

public class PdfPageRenderer : IPdfPageRenderer
{
	private const int ImageWidth = 1600;

	public Task<int> GetPageCountAsync(string filePath)
	{
		using ParcelFileDescriptor file = OpenFile(filePath);
		using PdfRenderer renderer = new PdfRenderer(file);
		return Task.FromResult(renderer.PageCount);
	}

	public Task<byte[]> RenderPageAsync(string filePath, int pageNumber)
	{
		using ParcelFileDescriptor file = OpenFile(filePath);
		using PdfRenderer renderer = new PdfRenderer(file);
		using PdfRenderer.Page page = renderer.OpenPage(pageNumber - 1);

		int imageHeight = ImageWidth * page.Height / page.Width;
		using Bitmap bitmap = Bitmap.CreateBitmap(ImageWidth, imageHeight, Bitmap.Config.Argb8888!)!;
		bitmap.EraseColor(Android.Graphics.Color.White);
		page.Render(bitmap, null, null, PdfRenderMode.ForDisplay);

		using MemoryStream stream = new MemoryStream();
		bitmap.Compress(Bitmap.CompressFormat.Png!, 100, stream);
		return Task.FromResult(stream.ToArray());
	}

	private static ParcelFileDescriptor OpenFile(string filePath)
	{
		Java.IO.File file = new Java.IO.File(filePath);
		return ParcelFileDescriptor.Open(file, ParcelFileMode.ReadOnly)!;
	}
}
