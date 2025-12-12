using System;
using System.Collections.Generic;
using System.Text;

namespace TableOfAcces
{
    public class ModelsAccess
    {
        public static List<string> users = new List<string>() {"Макс","Дискотека авария","Сергей Бурунов"};
        public static List<string> files = new List<string>() {"Файл 1", "Файл 2", "Файл 3"};
        public static List<List<int>> access = new List<List<int>>()
        {
            new List<int>() { 0,1, 2, 0 },
            new List<int>() { 1,1, 1, 1 },
            new List<int>() { 0,2, 2, 2 }
        };
    }
    
}
