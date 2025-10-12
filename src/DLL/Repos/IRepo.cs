using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.Repos
{
    public interface IRepo<T> where T : class
    {
        List<T> GetAll();
        T Get(int id);
        List<T> Search(string name, double? calorie, string filter);
        bool Insert(T obj);
        bool Update(T obj);
        bool Delete(int id);
        void Save();
    }
}
