void setup() {
  Serial.begin(115200); // initialize serial communications
}
 
void loop() {
  // read the input pin:
  //player 1
  int slider1 = analogRead(A0); //left
  int slider2 = analogRead(A1); //right
  int potentiometer1 = analogRead(A2);
  //player 2
  int slider3 = analogRead(A3); //left
  int slider4 = analogRead(A4); //right
  int potentiometer2 = analogRead(A5);   
  
  String sendData = String(slider1) + ";" + String(slider2) + ";" + String(potentiometer1) + ";" + String(slider3)+ ";"  + String(slider4)+ ";" + String(potentiometer2); 
  Serial.println(sendData);
  delay(1);                                            
}
