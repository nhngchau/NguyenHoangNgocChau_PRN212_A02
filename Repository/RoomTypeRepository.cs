using BusinessObject;
using DataAccess;
using System.Collections.Generic;

namespace Repository
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        // Dòng 10:
        public RoomType GetRoomTypeById(int id) => RoomTypeDAO.Instance.GetRoomTypeById(id);

        // Dòng 11:
        public void AddRoomType(RoomType roomType) => RoomTypeDAO.Instance.AddRoomType(roomType);

        // Dòng 12:
        public void UpdateRoomType(RoomType roomType) => RoomTypeDAO.Instance.UpdateRoomType(roomType);

        // Dòng 13:
        public void DeleteRoomType(int id) => RoomTypeDAO.Instance.DeleteRoomType(id);

        // Hàm này có thể nằm ở IRoomRepository hoặc IRoomTypeRepository
        public List<RoomType> GetRoomTypes() => RoomTypeDAO.Instance.GetRoomTypes();
    }
}