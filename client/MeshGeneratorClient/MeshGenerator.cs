using System;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.IO;

public class MeshGenerator : IDisposable
{
    private IntPtr _handle;
    private bool _disposed = false;

    // Импорт функций из DLL
    [DllImport("MakeDHexaMesh_DLL.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    private static extern IntPtr CreateMeshGenerator();

    [DllImport("MakeDHexaMesh_DLL.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void DestroyMeshGenerator(IntPtr handle);

    [DllImport("MakeDHexaMesh_DLL.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    private static extern int GenerateMeshFromFiles(IntPtr handle, string working_directory);

    [DllImport("MakeDHexaMesh_DLL.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    private static extern IntPtr GetLastErrorMessage(IntPtr handle);

    [DllImport("MakeDHexaMesh_DLL.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int GetProgress(IntPtr handle);

    public MeshGenerator()
    {
        _handle = CreateMeshGenerator();
        if (_handle == IntPtr.Zero)
        {
            throw new Exception("Failed to create mesh generator instance");
        }
    }

    public bool Generate(string workingDirectory)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(workingDirectory))
        {
            throw new ArgumentException("Working directory cannot be null or empty", nameof(workingDirectory));
        }

        // Нормализация пути (преобразует относительные пути в абсолютные)
        workingDirectory = Path.GetFullPath(workingDirectory);

        if (!Directory.Exists(workingDirectory))
        {
            throw new DirectoryNotFoundException($"Directory not found: {workingDirectory}");
        }

        // Проверка наличия обязательных файлов
        string[] requiredFiles = { "meshgen.inp", "obs_site.dat" };
        foreach (string file in requiredFiles)
        {
            string filePath = Path.Combine(workingDirectory, file);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Required file not found: {file}", filePath);
            }
        }

        int result = GenerateMeshFromFiles(_handle, workingDirectory);

        if (result < 0)
        {
            string errorMessage = LastError;
            string detailedError = $"Mesh generation failed (error code: {result})";

            if (!string.IsNullOrEmpty(errorMessage) && errorMessage != "No error")
            {
                detailedError += $": {errorMessage}";
            }

            throw new Exception(detailedError);
        }

        return result == 0;
    }

    public string LastError
    {
        get
        {
            ThrowIfDisposed();
            IntPtr errorPtr = GetLastErrorMessage(_handle);
            string error = Marshal.PtrToStringAnsi(errorPtr) ?? "No error";
            return error == "No error" ? string.Empty : error;
        }
    }

    public int Progress
    {
        get
        {
            ThrowIfDisposed();
            return GetProgress(_handle);
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(MeshGenerator));
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (_handle != IntPtr.Zero)
            {
                DestroyMeshGenerator(_handle);
                _handle = IntPtr.Zero;
            }
            _disposed = true;
        }
    }

    ~MeshGenerator()
    {
        Dispose(false);
    }
}