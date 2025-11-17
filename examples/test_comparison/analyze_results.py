import os
import numpy as np
from pathlib import Path
import sys

def analyze_file_differences(file1, file2):
    """
    Детальный анализ различий между файлами
    """
    print(f"\n🔍 ДЕТАЛЬНЫЙ АНАЛИЗ: {os.path.basename(file1)}")
    
    with open(file1, 'r') as f1, open(file2, 'r') as f2:
        lines1 = f1.readlines()
        lines2 = f2.readlines()
    
    # Статистика по строкам
    print(f"📏 Количество строк: {len(lines1)} vs {len(lines2)}")
    
    # Сравнение числовых данных
    all_numbers1 = []
    all_numbers2 = []
    
    for i, (line1, line2) in enumerate(zip(lines1, lines2)):
        nums1 = [float(x) for x in line1.split() if _is_float(x)]
        nums2 = [float(x) for x in line2.split() if _is_float(x)]
        
        all_numbers1.extend(nums1)
        all_numbers2.extend(nums2)
    
    if all_numbers1 and all_numbers2:
        arr1 = np.array(all_numbers1)
        arr2 = np.array(all_numbers2)
        
        min_len = min(len(arr1), len(arr2))
        arr1 = arr1[:min_len]
        arr2 = arr2[:min_len]
        
        differences = np.abs(arr1 - arr2)
        max_diff = np.max(differences)
        mean_diff = np.mean(differences)
        std_diff = np.std(differences)
        
        print(f"📊 Статистика числовых различий:")
        print(f"   Максимальное различие: {max_diff:.2e}")
        print(f"   Среднее различие: {mean_diff:.2e}")
        print(f"   Стандартное отклонение: {std_diff:.2e}")
        print(f"   Количество сравнений: {min_len}")
        
        # Гистограмма различий
        if max_diff > 0:
            bins = np.linspace(0, max_diff, 10)
            hist, _ = np.histogram(differences, bins=bins)
            print(f"   Распределение различий: {hist}")

def _is_float(value):
    try:
        float(value)
        return True
    except (ValueError, TypeError):
        return False

def main():
    if len(sys.argv) != 3:
        print("Использование: python analyze_results.py <файл1> <файл2>")
        return
    
    analyze_file_differences(sys.argv[1], sys.argv[2])

if __name__ == "__main__":
    main()