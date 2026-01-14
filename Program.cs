// 장비에 대한 동작 구현 (L1 장비 시뮬레이터)
// TCP/IP의 Server로 구현
using System;
using System.Net;
using System.Net.Sockets; // TCP/IP
using System.Threading; // 멀티스레딩

class Program
{
  static void Main()
  {
    // 클라이언트 연결을 받기 위한 서버 생성, 모든 IP 허용, port 번호 5001
    TcpListener server = new TcpListener(IPAddress.Any, 5001);
    server.Start();
    Console.WriteLine("[L1 장비 가동] 수집기 접속 대기 중... (Port : 5001)");

    while(true) // 무한 반복문 생성
    {
      // 수집기(L2)가 접속할 때까지 대기(Blocking)
      using (TcpClient client = server.AcceptTcpClient())
      using (NetworkStream stream = client.GetStream())
      {
        Console.WriteLine("수집기(L2) 연결 확인");
        // 메서드 호출
      }
      Console.WriteLine("수집기 연결 해제, 대기 상태");
    }
  }

  static void RunDeviceLoop(TcpClient client, NetworkStream stream)
  {
    Random rand = new Random(); // 양품, 불량을 랜덤하게 생성
    int tick = 0; // 반복 횟수를 누적

    try
    {
      while(client.Connected)
      {
       tick++;
       byte msgType = 0x10; // 16진법 표기, 실시간 온도 데이터
       int value = rand.Next(20, 90); // 20 ~ 90 사이의 임의의 정수값 생성

       // 5초 마다 생산 완료 데이터 생성
       if (tick % 5 == 0)
        {
          msgType = 0x20; // 생산 실적
          value = (rand.NextDouble() > 0.1) ? 1 : 0; // 90% 양품, 10% 불량 판별
        }

        // 패킷 생성 및 전송
        byte[] packet = CreatePacket(msgType, value);
        stream.Write(packet, 0, packet.Length);

        Console.WriteLine($"[L1 -> L2] 송신: {msgType:X} | 값: {value}");

        Thread.Sleep(1000);
      }
    }
    catch
    {
      Console.WriteLine("연결이 끊김.");  
    }
  }
  static byte[] CreatePacket(byte type, int val)
  {
    byte[] packet = new byte[7];
    packet[0] = 0x02; // STX
    packet[1] = type; // 생산 실적 보고인지, 온도 인지
    Array.Copy(BitConverter.GetBytes(val), 0, packet, 2, 4);
    packet[6] = 0x03;
    return packet;
  }
}