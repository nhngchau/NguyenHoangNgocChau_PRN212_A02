using BusinessObject;
using DataAccess;
using System.Collections.Generic;

namespace Repository
{
    public class RoomRepository : IRoomRepository
    {
        public List<RoomInformation> GetRooms() => RoomDAO.Instance.GetRooms();
        public List<RoomType> GetRoomTypes() => RoomTypeDAO.Instance.GetRoomTypes();
        public void AddRoom(RoomInformation room) => RoomDAO.Instance.AddRoom(room);
        public void UpdateRoom(RoomInformation room) => RoomDAO.Instance.UpdateRoom(room);
        public void DeleteRoom(int roomId) => RoomDAO.Instance.DeleteRoom(roomId);
    }
}