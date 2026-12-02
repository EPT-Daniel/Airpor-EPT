# ESP32 Arduino

Exemplo: `firmware/esp32/airport_telemetry.ino`. Requer ESP32 Arduino core,
ArduinoJson 7 e acesso Wi-Fi/NTP. Abra no Arduino IDE, selecione a placa e copie
`config.example.h` para `config.h` local (ignorado pelo Git).

Provisionar um dispositivo pelo docente; configurar DEVICE_ID, DEVICE_API_KEY,
WIFI_SSID/PASSWORD e API_URL. HTTPS usa `WiFiClientSecure` com ROOT_CA pública;
não desativa validação TLS. Para HTTP num laboratório isolado, API_URL pode usar
http e o exemplo seleciona WiFiClient. NTP fornece timestamps UTC.

O firmware envia temperatura/humidade fictícias a cada dez segundos, UUID v4
aleatório por evento, sequência crescente e envelope idêntico ao simulador.
O serial só mostra código HTTP, nunca a chave. Depois de falha de rede,
uma aplicação real pode guardar e reenviar o mesmo envelope preservando EventId;
o servidor conserva a receção duplicada para análise pedagógica.

O exemplo não implementa leitura física de sensores nem os algoritmos dos grupos.
Compilação/upload da placa deve ser verificada no Arduino IDE com o hardware
disponível; não existe toolchain Arduino no ambiente de desenvolvimento inicial.
