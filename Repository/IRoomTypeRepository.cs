using BusinessObject;
using System.Collections.Generic;

namespace Repository
{
    public interface IRoomTypeRepository
    {
        List<RoomType> GetRoomTypes();
        RoomType GetRoomTypeById(int id);
        void AddRoomType(RoomType roomType);
        void UpdateRoomType(RoomType roomType);
        void DeleteRoomType(int id);
    }
}