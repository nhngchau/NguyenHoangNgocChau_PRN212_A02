using BusinessObject;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    public class RoomDAO
    {
        private static RoomDAO instance = null;
        private static readonly object instanceLock = new object();
        private RoomDAO() { }
        public static RoomDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new RoomDAO();
                    }
                    return instance;
                }
            }
        }

        public List<RoomInformation> GetRooms()
        {
            using (var context = new FUMiniHotelContext())
            {
                return context.RoomInformations.Include(r => r.RoomType).ToList();
            }
        }

        public void AddRoom(RoomInformation room)
        {
            using (var context = new FUMiniHotelContext())
            {
                context.RoomInformations.Add(room);
                context.SaveChanges();
            }
        }

        public void UpdateRoom(RoomInformation room)
        {
            using (var context = new FUMiniHotelContext())
            {
                context.Entry(room).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteRoom(int roomId)
        {
            using (var context = new FUMiniHotelContext())
            {
                var room = context.RoomInformations.Find(roomId);
                if (room == null) return;

                bool isInBooking = context.BookingDetails.Any(bd => bd.RoomID == roomId);

                if (isInBooking)
                {
                    room.RoomStatus = 0; 
                    context.Update(room);
                }
                else
                {
                    context.RoomInformations.Remove(room); 
                }
                context.SaveChanges();
            }
        }
    }
}