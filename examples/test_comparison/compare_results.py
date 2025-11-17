import os
import filecmp
import sys
from pathlib import Path

def compare_files(file1, file2, tolerance=1e-10, verbose=True):
    """
    Сравнивает два файла с возможностью задать допуск для числовых значений
    
    Args:
        file1: путь к первому файлу
        file2: путь ко второму файлу  
        tolerance: допуск для сравнения чисел
        verbose: вывод подробной информации
    
    Returns:
        bool: True если файлы идентичны, False если есть различия
    """
    
    if not os.path.exists(file1):
        print(f"❌ Файл не найден: {file1}")
        return False
        
    if not os.path.exists(file2):
        print(f"❌ Файл не найден: {file2}")
        return False
    
    print(f"\n📊 Сравниваем файлы:")
    print(f"   Исходник: {file1}")
    print(f"   Библиотека: {file2}")
    
    # Бинарное сравнение (самое строгое)
    if filecmp.cmp(file1, file2, shallow=False):
        print("✅ Файлы идентичны (бинарное сравнение)")
        return True
    
    # Если бинарно не совпадают, сравниваем построчно
    try:
        with open(file1, 'r', encoding='utf-8') as f1, open(file2, 'r', encoding='utf-8') as f2:
            lines1 = f1.readlines()
            lines2 = f2.readlines()
    except UnicodeDecodeError:
        # Если не текстовые файлы, сравниваем как бинарные
        print("❌ Файлы не являются текстовыми и различаются бинарно")
        return False
    
    # Проверяем количество строк
    if len(lines1) != len(lines2):
        print(f"❌ Разное количество строк: {len(lines1)} vs {len(lines2)}")
        return False
    
    differences = []
    line_num = 1
    
    for line1, line2 in zip(lines1, lines2):
        # Убираем пробелы в начале и конце
        stripped1 = line1.strip()
        stripped2 = line2.strip()
        
        # Если строки идентичны, переходим к следующей
        if stripped1 == stripped2:
            line_num += 1
            continue
        
        # Пробуем сравнить как числа (если строки содержат числа)
        try:
            # Разбиваем строки на слова/числа
            nums1 = [float(x) for x in stripped1.split() if _is_float(x)]
            nums2 = [float(x) for x in stripped2.split() if _is_float(x)]
            
            if len(nums1) == len(nums2) and len(nums1) > 0:
                # Сравниваем числа с допуском
                all_close = all(abs(a - b) <= tolerance for a, b in zip(nums1, nums2))
                if all_close:
                    if verbose:
                        print(f"⚠️  Строка {line_num}: числовые значения совпадают в пределах допуска {tolerance}")
                    line_num += 1
                    continue
                else:
                    differences.append((line_num, stripped1, stripped2, "NUMERIC_DIFF"))
            else:
                differences.append((line_num, stripped1, stripped2, "TEXT_DIFF"))
                
        except (ValueError, TypeError):
            # Если не получается сравнить как числа, считаем текстовым различием
            differences.append((line_num, stripped1, stripped2, "TEXT_DIFF"))
        
        line_num += 1
    
    if not differences:
        print("✅ Файлы идентичны (после нормализации)")
        return True
    else:
        print(f"❌ Найдено {len(differences)} различий:")
        for diff in differences[:10]:  # Показываем первые 10 различий
            line_num, line1, line2, diff_type = diff
            print(f"   Строка {line_num}:")
            print(f"      Исходник: {line1}")
            print(f"      Библиотека: {line2}")
            print(f"      Тип: {diff_type}")
        
        if len(differences) > 10:
            print(f"   ... и еще {len(differences) - 10} различий")
        
        return False

def _is_float(value):
    """Проверяет, можно ли преобразовать значение в float"""
    try:
        float(value)
        return True
    except (ValueError, TypeError):
        return False

def compare_directories(dir1, dir2, file_extensions=None):
    """
    Сравнивает все файлы в двух директориях
    
    Args:
        dir1: первая директория (исходник)
        dir2: вторая директория (библиотека)
        file_extensions: список расширений для сравнения (None = все файлы)
    """
    if not os.path.exists(dir1):
        print(f"❌ Директория не найдена: {dir1}")
        return False
        
    if not os.path.exists(dir2):
        print(f"❌ Директория не найдена: {dir2}")
        return False
    
    print("=" * 60)
    print("🔍 ЗАПУСК СРАВНЕНИЯ РЕЗУЛЬТАТОВ")
    print("=" * 60)
    print(f"Исходник: {dir1}")
    print(f"Библиотека: {dir2}")
    print("=" * 60)
    
    # Получаем список файлов для сравнения
    files1 = set(os.listdir(dir1))
    files2 = set(os.listdir(dir2))
    
    common_files = files1.intersection(files2)
    
    if file_extensions:
        common_files = [f for f in common_files 
                       if any(f.endswith(ext) for ext in file_extensions)]
    
    if not common_files:
        print("❌ Нет общих файлов для сравнения")
        return False
    
    print(f"📁 Найдено {len(common_files)} общих файлов для сравнения")
    
    all_match = True
    results = {}
    
    for filename in sorted(common_files):
        file1 = os.path.join(dir1, filename)
        file2 = os.path.join(dir2, filename)
        
        match = compare_files(file1, file2, tolerance=1e-10, verbose=True)
        results[filename] = match
        all_match = all_match and match
    
    print("\n" + "=" * 60)
    print("📈 ИТОГИ СРАВНЕНИЯ:")
    print("=" * 60)
    
    for filename, match in results.items():
        status = "✅ СОВПАДАЕТ" if match else "❌ РАЗЛИЧАЕТСЯ"
        print(f"{filename}: {status}")
    
    if all_match:
        print("\n🎉 ВСЕ ФАЙЛЫ ИДЕНТИЧНЫ! Библиотека работает корректно!")
        return True
    else:
        print("\n⚠️  Есть различия в файлах. Требуется дополнительная проверка.")
        return False

def main():
    """Основная функция для запуска сравнения"""
    if len(sys.argv) != 3:
        print("Использование: python compare_results.py <директория_исходника> <директория_библиотеки>")
        print("Пример: python compare_results.py C:/test/original C:/test/dll")
        return
    
    dir1 = sys.argv[1]
    dir2 = sys.argv[2]
    
    # Сравниваем только ключевые выходные файлы
    target_files = ['.dat', '.vtk', '.txt']
    
    success = compare_directories(dir1, dir2, target_files)
    
    if success:
        print("\n🎊 ТЕСТ ПРОЙДЕН УСПЕШНО!")
        return 0
    else:
        print("\n🔧 ТРЕБУЕТСЯ ДОПОЛНИТЕЛЬНАЯ ПРОВЕРКА!")
        return 1

if __name__ == "__main__":
    sys.exit(main())