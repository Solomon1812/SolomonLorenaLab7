using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using SolomonLorenaLab7.Models;


//Aceasta clasa va contine cod pentru crearea, citirea,
//scrierea si stergerea datelor. Utilizam API-uri SQLite asincrone pentru a pune operatiile pe
//baza de date in thread-uri de background. Constructorul clasei ShoppingListDatabase ia
//ca si argument calea catre fisierul de tip baza de date

namespace SolomonLorenaLab7.Data
{
    public class ShoppingListDatabase
    {
        readonly SQLiteAsyncConnection _database;
        public ShoppingListDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ShopList>().Wait();
        }
        public Task<List<ShopList>> GetShopListsAsync()
        {
            return _database.Table<ShopList>().ToListAsync();
        }
        public Task<ShopList> GetShopListAsync(int id)
        {
            return _database.Table<ShopList>()
            .Where(i => i.ID == id)
           .FirstOrDefaultAsync();
        }

        public Task<int> SaveShopListAsync(ShopList slist)
        {
            if (slist.ID != 0)
            {
                return _database.UpdateAsync(slist);
            }
            else
            {
                return _database.InsertAsync(slist);
            }
        }
        public Task<int> DeleteShopListAsync(ShopList slist)
        {
            return _database.DeleteAsync(slist);
        }

    }
}
