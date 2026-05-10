using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class BookDetailRepo : IBookDetail
    {
        public readonly AppDb _appDb;
        public BookDetailRepo(AppDb appDb)
        {
            _appDb = appDb;
        }

        public async Task<bool> AddBook(BookDetail book)
        {
            try
            {
                _appDb.BookDetail.Add(book);
                await _appDb.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {

                return false;
            }

        }

        public async Task<List<BookDetail>> ViewAllBooks()
        {
            var res = await _appDb.BookDetail.ToListAsync();
            return res;
        }

        public async Task<bool> RemoveBook(int Id)
        {
            try
            {
                var res = await _appDb.BookDetail.FindAsync(Id);
                if (res != null)
                {
                    _appDb.BookDetail.Remove(res);
                    await _appDb.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<BookDetail> ViewBookById(int Id)
        {
            var res = await(from b in _appDb.BookDetail select b).Where(x => x.Id == Id).AsNoTracking().FirstOrDefaultAsync();
            return res;
        }
    }
}
