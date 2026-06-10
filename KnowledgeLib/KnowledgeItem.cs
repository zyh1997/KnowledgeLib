using System;

namespace KnowledgeLib
{
    /// <summary>
    /// 知识条目数据模型
    /// </summary>
    public class KnowledgeItem
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string Solution { get; set; }
        public string Category { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }

        public KnowledgeItem()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Category}] {Question}";
        }

        /// <summary>
        /// 将知识条目序列化为文本格式
        /// </summary>
        public string ToFileFormat()
        {
            return $"ID:{Id}|Q:{Question}|S:{Solution}|C:{Category}|CT:{CreateTime:yyyy-MM-dd HH:mm:ss}|UT:{UpdateTime:yyyy-MM-dd HH:mm:ss}";
        }

        /// <summary>
        /// 从文本格式解析知识条目
        /// </summary>
        public static KnowledgeItem FromFileFormat(string line)
        {
            try
            {
                var item = new KnowledgeItem();
                var parts = line.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var part in parts)
                {
                    var keyValue = part.Split(new[] { ':' }, 2);
                    if (keyValue.Length != 2) continue;

                    switch (keyValue[0])
                    {
                        case "ID":
                            item.Id = int.Parse(keyValue[1]);
                            break;
                        case "Q":
                            item.Question = keyValue[1];
                            break;
                        case "S":
                            item.Solution = keyValue[1];
                            break;
                        case "C":
                            item.Category = keyValue[1];
                            break;
                        case "CT":
                            item.CreateTime = DateTime.Parse(keyValue[1]);
                            break;
                        case "UT":
                            item.UpdateTime = DateTime.Parse(keyValue[1]);
                            break;
                    }
                }

                return item;
            }
            catch
            {
                return null;
            }
        }
    }
}
