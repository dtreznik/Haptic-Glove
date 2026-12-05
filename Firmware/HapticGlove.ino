const int sensorPins[9] = {4, 5, 6, 7, 15, 16, 17, 18, 8};

const int NUM_SENSORS = 9;
const int NUM_SAMPLES = 32;

int opened[NUM_SENSORS] = {0};
int closed[NUM_SENSORS] = {0};

void(* resetFunc)(void) = 0;

void setup() {
  Serial.begin(9600);

  for (int i = 0; i < NUM_SENSORS; i++) {
    pinMode(sensorPins[i], INPUT);
  }

  Serial.println("open hand");
  delay(2000);

  // Calibrate open hand
  for (int i = 0; i < NUM_SENSORS; i++) {
    long total = 0;

    for (int j = 0; j < NUM_SAMPLES; j++) {
      total += analogRead(sensorPins[i]);
    }

    opened[i] = total / NUM_SAMPLES;
  }

  Serial.println("close hand");
  delay(2000);

  // Calibrate closed hand
  for (int i = 0; i < NUM_SENSORS; i++) {
    long total = 0;

    for (int j = 0; j < NUM_SAMPLES; j++) {
      total += analogRead(sensorPins[i]);
    }

    closed[i] = total / NUM_SAMPLES;
  }

  delay(5000);
}

void loop() {
  if (Serial.available() > 0) {
    char command = Serial.read();

    if (command == 'R') {
      resetFunc();
    }
  }

  int values[NUM_SENSORS];

  // Read and average all nine sensors
  for (int i = 0; i < NUM_SENSORS; i++) {
    long total = 0;

    for (int j = 0; j < NUM_SAMPLES; j++) {
      total += analogRead(sensorPins[i]);
    }

    int rawValue = total / NUM_SAMPLES;

    // Convert sensor reading to 0–90 degrees
    if (closed[i] == opened[i]) {
      values[i] = 0;
    } else {
      values[i] = (int)(
        ((float)(rawValue - opened[i]) /
        (closed[i] - opened[i])) * 90.0
      );
    }

    values[i] = constrain(values[i], 0, 90);
  }

  // Send all nine values, separated by commas
  for (int i = 0; i < NUM_SENSORS; i++) {
    Serial.print(values[i]);

    if (i < NUM_SENSORS - 1) {
      Serial.print(",");
    }
  }

  Serial.println();
}
