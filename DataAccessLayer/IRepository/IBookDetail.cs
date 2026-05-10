using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.IRepository
{
    public interface IBookDetail
    {
        public Task<bool> AddBook(BookDetail book);
        public Task<List<BookDetail>> ViewAllBooks();
        public Task<bool> RemoveBook(int Id);
        public Task<BookDetail> ViewBookById (int Id);
    }
}
