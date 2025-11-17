using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        string workingDirectory;

        // Обработка аргументов командной строки
        if (args.Length > 0)
        {
            workingDirectory = args[0];
        }
        else
        {
            // Если аргументов нет, используем текущую директорию
            workingDirectory = Directory.GetCurrentDirectory();

            Console.WriteLine("No working directory specified. Using current directory:");
            Console.WriteLine($"  {workingDirectory}");
            Console.WriteLine();
        }

        // Проверяем существование директории
        if (!Directory.Exists(workingDirectory))
        {
            Console.WriteLine($"❌ Error: Directory not found: {workingDirectory}");
            Console.WriteLine();
            ShowUsage();
            WaitForExit();
            return;
        }

        // Проверяем наличие обязательных файлов
        string[] requiredFiles = { "meshgen.inp", "obs_site.dat" };
        bool allFilesExist = true;

        foreach (string file in requiredFiles)
        {
            string filePath = Path.Combine(workingDirectory, file);
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"❌ Error: Required file not found: {file}");
                Console.WriteLine($"   Expected at: {filePath}");
                allFilesExist = false;
            }
        }

        if (!allFilesExist)
        {
            Console.WriteLine();
            ShowUsage();
            WaitForExit();
            return;
        }

        Console.WriteLine("=== Mesh Generator Client ===");
        Console.WriteLine($"Working directory: {workingDirectory}");
        Console.WriteLine();

        try
        {
            using (var generator = new MeshGenerator())
            {
                Console.WriteLine("Starting mesh generation...");

                // Запускаем в отдельном потоке для отслеживания прогресса
                var generationTask = System.Threading.Tasks.Task.Run(() =>
                {
                    return generator.Generate(workingDirectory);
                });

                // Отслеживаем прогресс
                DateTime startTime = DateTime.Now;
                while (!generationTask.IsCompleted)
                {
                    int progress = generator.Progress;
                    if (progress >= 0)
                    {
                        TimeSpan elapsed = DateTime.Now - startTime;
                        Console.Write($"\rProgress: {progress}% | Elapsed: {elapsed:mm\\:ss}");
                    }
                    Thread.Sleep(500);
                }

                Console.WriteLine(); // Новая строка после прогресса

                if (generationTask.Result)
                {
                    TimeSpan totalTime = DateTime.Now - startTime;
                    Console.WriteLine($"✓ Mesh generation completed successfully! Time: {totalTime:mm\\:ss}");
                    Console.WriteLine();
                    Console.WriteLine("Generated files:");

                    string[] outputFiles = {
                        "mesh.dat",
                        "resistivity_block_iter0.dat",
                        "MeshData.vtk",
                        "depth.vtk"
                    };

                    bool anyFilesCreated = false;
                    foreach (string file in outputFiles)
                    {
                        string filePath = Path.Combine(workingDirectory, file);
                        if (File.Exists(filePath))
                        {
                            FileInfo fileInfo = new FileInfo(filePath);
                            Console.WriteLine($"  ✓ {file} ({FormatFileSize(fileInfo.Length)})");
                            anyFilesCreated = true;
                        }
                    }

                    if (!anyFilesCreated)
                    {
                        Console.WriteLine("  ⚠ No output files were created");
                    }
                }
                else
                {
                    Console.WriteLine($"❌ Generation failed. Error: {generator.LastError}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Unexpected error: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"  Details: {ex.InnerException.Message}");
            }
        }

        WaitForExit();
    }

    static void ShowUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  MeshGeneratorClient.exe <working_directory>");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  MeshGeneratorClient.exe C:\\MyProject\\input");
        Console.WriteLine("  MeshGeneratorClient.exe .                          (current directory)");
        Console.WriteLine("  MeshGeneratorClient.exe ..\\input                   (parent input directory)");
        Console.WriteLine();
        Console.WriteLine("Required files in working directory:");
        Console.WriteLine("  - meshgen.inp              (mesh generation parameters)");
        Console.WriteLine("  - obs_site.dat             (observation sites)");
        Console.WriteLine("  - topo.xyz                 (topography data, optional)");
        Console.WriteLine();
        Console.WriteLine("Output files:");
        Console.WriteLine("  - mesh.dat                 (mesh data for FEMTIC)");
        Console.WriteLine("  - resistivity_block_iter0.dat (initial resistivity values)");
        Console.WriteLine("  - MeshData.vtk             (visualization for ParaView)");
        Console.WriteLine("  - depth.vtk                (surface mesh visualization)");
    }

    static void WaitForExit()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static string FormatFileSize(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        int counter = 0;
        decimal number = bytes;

        while (Math.Round(number / 1024) >= 1)
        {
            number /= 1024;
            counter++;
        }

        return $"{number:n1} {suffixes[counter]}";
    }
}