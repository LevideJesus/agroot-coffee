#include <Arduino.h>


const int LED_PIN = 2;

void setup() {
  
  Serial.begin(115200);
  pinMode(LED_PIN, OUTPUT);
  Serial.print("Agroot ESP32 started!");

}

void loop() {
  Serial.println("LED on");
  digitalWrite(LED_PIN, HIGH);
  delay(1000);
  Serial.println("LED off!");
  digitalWrite(LED_PIN, LOW);
  delay(1000);
}

