using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MessageResponse
    {
        public string status { get; set; }
        public string error { get; set; }
        public List<MessageData> data { get; set; }
    }

    public class MessageData
    {
        public string message { get; set; }
        public string cnNumber { get; set; }
        public string ticketID { get; set; }

    }
    public class GetAPIResponse
    {
        public string status { get; set; }
        public string error { get; set; }
        public int totalrecords { get; set; }
        public object data { get; set; }
    }
    public class GetUpdateAPIResponse
    {
        public string status { get; set; }
        public string error { get; set; }
        public object data { get; set; }
    }
    public class CNResponse
    {
        public string status { get; set; }
        public string error { get; set; }
        public MessageData data { get; set; }
    }
    public class UserResponse
    {
        public int UserId { get; set; }
        public string Email { get; set; }
    }
}
