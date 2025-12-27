'use client';

import { useEffect, useState } from 'react';
import * as signalR from '@microsoft/signalr';

interface NatsEvent {
  id: string;
  type: string;
  data: any;
  timestamp: Date;
}

export function useNatsEvents() {
  const [events, setEvents] = useState<NatsEvent[]>([]);
  const [isConnected, setIsConnected] = useState(false);

  useEffect(() => {
    // Create SignalR connection
    const connection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5000/eventhub')
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Information)
      .build();

    // Handle incoming events
    connection.on('ReceiveEvent', (eventType: string, eventData: string) => {
      try {
        const parsedData = JSON.parse(eventData);
        const newEvent: NatsEvent = {
          id: Math.random().toString(36).substring(7),
          type: eventType,
          data: parsedData,
          timestamp: new Date(),
        };

        setEvents((prev) => [newEvent, ...prev].slice(0, 50)); // Keep last 50 events
        console.log('Received event:', eventType, parsedData);
      } catch (error) {
        console.error('Error parsing event data:', error);
      }
    });

    // Start connection
    const startConnection = async () => {
      try {
        await connection.start();
        console.log('Connected to SignalR hub');
        setIsConnected(true);
      } catch (error) {
        console.error('Error connecting to SignalR:', error);
        setIsConnected(false);
        // Retry after 5 seconds
        setTimeout(startConnection, 5000);
      }
    };

    startConnection();

    // Handle reconnection
    connection.onreconnecting(() => {
      console.log('Reconnecting to SignalR...');
      setIsConnected(false);
    });

    connection.onreconnected(() => {
      console.log('Reconnected to SignalR');
      setIsConnected(true);
    });

    connection.onclose(() => {
      console.log('Disconnected from SignalR');
      setIsConnected(false);
      // Attempt to reconnect
      setTimeout(startConnection, 5000);
    });

    // Cleanup
    return () => {
      connection.stop();
    };
  }, []);

  return { events, isConnected };
}