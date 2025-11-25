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
            _database.CreateTableAsync<Product>().Wait();
            _database.CreateTableAsync<ListProduct>().Wait();

        }

        //Metode pentru ShopList
        public Task<int> SaveProductAsync(Product product)
        {
            if (product.ID != 0)
            {
                return _database.UpdateAsync(product);
            }
            else
            {
                return _database.InsertAsync(product);
            }
        }
        public Task<int> DeleteProductAsync(Product product)
        {
            return _database.DeleteAsync(product);
        }
        public Task<List<Product>> GetProductsAsync()
        {
            return _database.Table<Product>().ToListAsync();
        }



    }
}
