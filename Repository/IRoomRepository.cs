using BusinessObject;
using System.Collections.Generic;

namespace Repository
{
    public interface IRoomRepository
    {
        List<RoomInformation> GetRooms();
        List<RoomType> GetRoomTypes();
        void AddRoom(RoomInformation room);
        void UpdateRoom(RoomInformation room);
        void DeleteRoom(int roomId);
    }
}