using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using PhotoSimilarFinder.WinForms.Models;

namespace PhotoSimilarFinder.WinForms.ViewModels;

public class SimilarityResultViewModel : INotifyPropertyChanged
{
    private Image? _thumbnail;

    public SimilarityResultViewModel(SimilarityResult result)
    {
        Result = result;
    }

    public SimilarityResult Result { get; }

    public string FileName => Path.GetFileName(Result.FilePath);

    public string Directory => Path.GetDirectoryName(Result.FilePath) ?? string.Empty;

    public double Score => Result.Score;

    public Size Dimensions => Result.Dimensions;

    public long FileSizeBytes => Result.FileSizeBytes;

    public Image? Thumbnail
    {
        get => _thumbnail;
        private set
        {
            if (!ReferenceEquals(_thumbnail, value))
            {
                _thumbnail?.Dispose();
                _thumbnail = value;
                OnPropertyChanged(nameof(Thumbnail));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void UpdateThumbnail(Image? image) => Thumbnail = image;

    protected virtual void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public override string ToString() => Result.FilePath;
}

