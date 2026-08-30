# STM32 Temperature Monitoring System

This project is a real-time temperature monitoring system developed using an STM32 microcontroller and a C# Windows Forms application.

The STM32 reads the internal temperature sensor using ADC, calculates the temperature value, and transmits the data to the computer through UART communication. The Windows Forms application receives the transmitted data through a serial port and displays the temperature value in real time.

## Project Structure

The project consists of two main parts:

- `STM32/`  
  Contains the STM32CubeIDE firmware project responsible for temperature measurement and UART transmission.

- `WinForms/`  
  Contains the C# Windows Forms application responsible for receiving and displaying the temperature data.

## Hardware

- STM32 NUCLEO-F439ZI Development Board
- STM32F439ZITx Microcontroller
- USB / ST-LINK connection

## STM32 Firmware

The STM32 side of the project performs the following operations:

- Reads the internal temperature sensor using ADC1
- Uses 12-bit ADC resolution
- Converts the ADC value into voltage
- Calculates the temperature value from the measured voltage
- Uses TIM2 for periodic data transmission
- Sends temperature data through USART3
- Uses the Independent Watchdog (IWDG) for system reliability

## UART Communication

The calculated temperature value is transmitted from the STM32 to the computer through UART.

Communication settings:

- Baud Rate: `115200`
- Data Bits: `8`
- Stop Bits: `1`
- Parity: `None`

Example transmitted data:

```text
26.42
26.45
26.47
```

## Windows Forms Application

The Windows Forms application is developed in C# and communicates with the STM32 through a serial port.

Main features:

- Lists available COM ports
- Establishes serial communication with the STM32
- Receives temperature data in real time
- Displays the received temperature value on the user interface
- Allows the serial connection to be started and stopped from the application

## Technologies Used

- STM32CubeIDE
- STM32 HAL Library
- C
- C#
- .NET Windows Forms
- ADC
- UART
- Timer Interrupts
- Independent Watchdog

## How It Works

The general data flow of the project is:

```text
STM32 Internal Temperature Sensor
            ↓
           ADC
            ↓
   Temperature Calculation
            ↓
          TIM2
            ↓
         USART3
            ↓
           UART
            ↓
   Windows Forms Application
            ↓
   Real-Time Temperature Display
```

## Purpose

The purpose of this project is to demonstrate real-time sensor data acquisition, embedded system communication, and desktop application integration using STM32 and C#.

It also provides practical experience with ADC measurements, UART communication, timer interrupts, watchdog mechanisms, and serial port communication between an embedded system and a computer.


# 🇹🇷 Türkçe

# STM32 Sıcaklık İzleme Sistemi

Bu proje, STM32 mikrodenetleyicisi ve C# Windows Forms uygulaması kullanılarak geliştirilmiş gerçek zamanlı bir sıcaklık izleme sistemidir.

STM32, dahili sıcaklık sensörünü ADC üzerinden okur, sıcaklık değerini hesaplar ve elde edilen veriyi UART haberleşmesi aracılığıyla bilgisayara gönderir. Windows Forms uygulaması ise seri port üzerinden gelen veriyi alır ve sıcaklık değerini gerçek zamanlı olarak arayüzde gösterir.

## Proje Yapısı

Proje iki ana bölümden oluşmaktadır:

- `STM32/`  
  Sıcaklık ölçümü ve UART üzerinden veri gönderiminden sorumlu STM32CubeIDE firmware projesini içerir.

- `WinForms/`  
  Sıcaklık verisini seri port üzerinden alıp kullanıcı arayüzünde gösteren C# Windows Forms uygulamasını içerir.

## Donanım

- STM32 NUCLEO-F439ZI Geliştirme Kartı
- STM32F439ZITx Mikrodenetleyici
- USB / ST-LINK bağlantısı

## STM32 Firmware

Projenin STM32 tarafında aşağıdaki işlemler gerçekleştirilmektedir:

- Dahili sıcaklık sensörü ADC1 kullanılarak okunur
- 12-bit ADC çözünürlüğü kullanılır
- ADC değeri gerilim değerine dönüştürülür
- Ölçülen gerilim üzerinden sıcaklık değeri hesaplanır
- Periyodik veri gönderimi için TIM2 kullanılır
- Sıcaklık verisi USART3 üzerinden gönderilir
- Sistem güvenilirliğini artırmak amacıyla Independent Watchdog (IWDG) kullanılır

## UART Haberleşmesi

Hesaplanan sıcaklık değeri STM32 üzerinden bilgisayara UART haberleşmesi ile gönderilir.

Haberleşme ayarları:

- Baud Rate: `115200`
- Data Bits: `8`
- Stop Bits: `1`
- Parity: `None`

Gönderilen örnek veri:

```text
26.42
26.45
26.47
```

## Windows Forms Uygulaması

Windows Forms uygulaması C# ile geliştirilmiştir ve STM32 ile seri port üzerinden haberleşir.

Başlıca özellikleri:

- Kullanılabilir COM portlarını listeler
- STM32 ile seri haberleşme bağlantısı kurar
- Sıcaklık verisini gerçek zamanlı olarak alır
- Alınan sıcaklık değerini kullanıcı arayüzünde gösterir
- Seri bağlantının uygulama üzerinden başlatılıp durdurulmasını sağlar

## Kullanılan Teknolojiler

- STM32CubeIDE
- STM32 HAL Library
- C
- C#
- .NET Windows Forms
- ADC
- UART
- Timer Interrupts
- Independent Watchdog

## Çalışma Mantığı

Projenin genel veri akışı aşağıdaki gibidir:

```text
STM32 Dahili Sıcaklık Sensörü
            ↓
           ADC
            ↓
     Sıcaklık Hesaplama
            ↓
          TIM2
            ↓
         USART3
            ↓
           UART
            ↓
   Windows Forms Uygulaması
            ↓
 Gerçek Zamanlı Sıcaklık Gösterimi
```

## Projenin Amacı

Bu projenin amacı, STM32 ve C# kullanarak gerçek zamanlı sensör verisi toplama, gömülü sistem haberleşmesi ve masaüstü uygulama entegrasyonunu gerçekleştirmektir.

Proje aynı zamanda ADC ölçümü, UART haberleşmesi, timer kesmeleri, watchdog mekanizmaları ve bir gömülü sistem ile bilgisayar arasındaki seri port iletişimi konularında uygulamalı çalışma imkânı sağlamaktadır.
