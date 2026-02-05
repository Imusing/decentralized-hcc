using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace decentralized_hcc
{
    public class Peer
    {
        public string Id { get; set; }
        public string Address { get; set; }
        public int Port { get; set; }
        public TcpClient Client { get; set; }
        public Peer(string id, string address, int port)
        {
            Id = id;
            Address = address;
            Port = port;
            Client = new TcpClient();
        }

        public bool Connect()
        {
            try
            {
                Client.Connect(Address, Port);
                return true;
            }
            catch
            {
                Console.WriteLine($"Failed to connect to peer {Id} at {Address}:{Port}");
                return false;
            }
        }

        public void Disconnect()
        {
            if (Client.Connected)
            {
                Client.Close();
            }
        }

        public override string ToString()
        {
            return $"{Id} ({Address}:{Port})";
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
