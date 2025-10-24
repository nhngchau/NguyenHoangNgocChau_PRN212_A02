using BusinessObject;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    public class RoomTypeDAO
    {
        private static RoomTypeDAO instance = null;
        private static readonly object instanceLock = new object();
        private RoomTypeDAO() { }
        public static RoomTypeDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new RoomTypeDAO();
                    }
                    return instance;
                }
            }
        }

        public List<RoomType> GetRoomTypes()
        {
            using (var context = new FUMiniHotelContext())
            {
                return context.RoomTypes.AsNoTracking().ToList();
            }
        }

        public RoomType GetRoomTypeById(int id)
        {
            using (var context = new FUMiniHotelContext())
            {
                return context.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == id);
            }
        }

        public void AddRoomType(RoomType roomType)
        {
            using (var context = new FUMiniHotelContext())
            {
                context.RoomTypes.Add(roomType);
                context.SaveChanges();
            }
        }

        public void UpdateRoomType(RoomType roomType)
        {
            using (var context = new FUMiniHotelContext())
            {
                context.Entry(roomType).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteRoomType(int id)
        {
            using (var context = new FUMiniHotelContext())
            {
                var type = context.RoomTypes.Find(id);
                if (type != null)
                {
                    context.RoomTypes.Remove(type);
                    context.SaveChanges();
                }
            }
        }
    }
}