using BusinessObject;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    public class BookingDAO
    {
        private static BookingDAO instance = null;
        private static readonly object instanceLock = new object();
        private BookingDAO() { }
        public static BookingDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new BookingDAO();
                    }
                    return instance;
                }
            }
        }

  
        public List<BookingReservation> GetBookingReservations()
        {
            using (var context = new FUMiniHotelContext())
            {
                return context.BookingReservations
                              .Include(br => br.Customer)
                              .Include(br => br.BookingDetails)
                              .AsNoTracking()
                              .ToList();
            }
        }

        public void AddBooking(BookingReservation booking)
        {
            using (var context = new FUMiniHotelContext())
            {
                context.BookingReservations.Add(booking);
                context.SaveChanges();
            }
        }
        public List<BookingReservation> GetBookingsByCustomerId(int customerId)
        {
            using (var context = new FUMiniHotelContext())
            {
                return context.BookingReservations
                              .Include(br => br.Customer)
                              .Include(br => br.BookingDetails)
                              .Where(br => br.CustomerID == customerId)
                              .AsNoTracking()
                              .ToList();
            }
        }

        public void UpdateBooking(BookingReservation booking)
        {
            using (var context = new FUMiniHotelContext())
            {
                context.BookingReservations.Update(booking);
                context.SaveChanges();
            }
        }

        public void DeleteBooking(int bookingId)
        {
            using (var context = new FUMiniHotelContext())
            {
                var booking = context.BookingReservations.Find(bookingId);
                if (booking != null)
                {
                    context.BookingReservations.Remove(booking);
                    context.SaveChanges();
                }
            }
        }
    }
}