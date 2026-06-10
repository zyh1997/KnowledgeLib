using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;

class AppendBatch3
{
    static void Main()
    {
        string batch3File = "Batch3.txt";
        string knowledgeFile = "Knowledge.txt";

        if (!File.Exists(batch3File))
        {
            Console.WriteLine("错误：找不到Batch3.txt文件");
            return;
        }

        if (!File.Exists(knowledgeFile))
        {
            Console.WriteLine("错误：找不到Knowledge.txt文件");
            return;
        }

        // 读取Batch3.txt的内容
        var batch3Lines = File.ReadAllLines(batch3File, Encoding.UTF8);

        // 过滤掉空行和行号前缀，只保留实际的知识条目
        var batch3Items = batch3Lines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Where(line => line.Contains("ID:"))
            .Select(line => {
                // 去掉行号前缀（如"     1→"）
                int arrowIndex = line.IndexOf('→');
                return arrowIndex >= 0 ? line.Substring(arrowIndex + 1) : line;
            })
            .ToList();

        Console.WriteLine("从Batch3.txt中找到 " + batch3Items.Count + " 条知识条目");

        // 读取现有的Knowledge.txt
        var existingItems = File.ReadAllLines(knowledgeFile, Encoding.UTF8).ToList();
        Console.WriteLine("Knowledge.txt当前有 " + existingItems.Count + " 条记录");

        // 追加新条目
        existingItems.AddRange(batch3Items);

        // 写回Knowledge.txt
        File.WriteAllLines(knowledgeFile, existingItems, Encoding.UTF8);

        Console.WriteLine("成功追加！Knowledge.txt现在共有 " + existingItems.Count + " 条记录");
    }
}
