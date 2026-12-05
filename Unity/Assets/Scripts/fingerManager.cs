using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO.Ports;
using System;
using System.Globalization;

public class fingerManager : MonoBehaviour
{
    public bendFinger pinky;
    public bendFinger ring;
    public bendFinger middle;
    public bendFinger pointer;
    public bendFinger thumb;

    public float lerpSpeed = 10f;

    SerialPort serialPort = new SerialPort("COM6", 9600);

    private float targetThumb = 0f;

    private float targetPointerLower = 0f;
    private float targetPointerUpper = 0f;

    private float targetMiddleLower = 0f;
    private float targetMiddleUpper = 0f;

    private float targetRingLower = 0f;
    private float targetRingUpper = 0f;

    private float targetPinkyLower = 0f;
    private float targetPinkyUpper = 0f;

    void Start()
    {
        serialPort.ReadTimeout = 50;
        serialPort.Open();
        serialPort.Write("R");
    }

    void Update()
    {
        if (serialPort.IsOpen)
        {
            try
            {
                string line = serialPort.ReadLine().Trim();

                // Print every message from Arduino
                Debug.Log(line);

                string[] values = line.Split(',');

                if (values.Length == 9)
                {
                    float[] parsed = new float[9];
                    bool valid = true;

                    for (int i = 0; i < 9; i++)
                    {
                        if (!float.TryParse(
                            values[i],
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out parsed[i]))
                        {
                            valid = false;
                            break;
                        }
                    }

                    if (valid)
                    {
                        targetThumb = parsed[0];

                        targetPointerLower = parsed[1];
                        targetPointerUpper = parsed[2];

                        targetMiddleLower = parsed[3];
                        targetMiddleUpper = parsed[4];

                        targetRingLower = parsed[5];
                        targetRingUpper = parsed[6];

                        targetPinkyLower = parsed[7];
                        targetPinkyUpper = parsed[8];

                        Debug.Log(
                            "Thumb: " + targetThumb +
                            " | Pointer: " + targetPointerLower +
                            ", " + targetPointerUpper +
                            " | Middle: " + targetMiddleLower +
                            ", " + targetMiddleUpper +
                            " | Ring: " + targetRingLower +
                            ", " + targetRingUpper +
                            " | Pinky: " + targetPinkyLower +
                            ", " + targetPinkyUpper
                        );
                    }
                }
            }
            catch (TimeoutException)
            {
                // No complete line received yet.
            }
            catch (InvalidOperationException)
            {
                // Serial port is no longer available.
            }
        }

        // Thumb: one sensor
        thumb.lb = Mathf.Lerp(
            thumb.lb, targetThumb, Time.deltaTime * lerpSpeed);

        // Pointer
        pointer.lb = Mathf.Lerp(
            pointer.lb, targetPointerLower, Time.deltaTime * lerpSpeed);

        pointer.mb = Mathf.Lerp(
            pointer.mb, targetPointerUpper, Time.deltaTime * lerpSpeed);

        // Middle
        middle.lb = Mathf.Lerp(
            middle.lb, targetMiddleLower, Time.deltaTime * lerpSpeed);

        middle.mb = Mathf.Lerp(
            middle.mb, targetMiddleUpper, Time.deltaTime * lerpSpeed);

        // Ring
        ring.lb = Mathf.Lerp(
            ring.lb, targetRingLower, Time.deltaTime * lerpSpeed);

        ring.mb = Mathf.Lerp(
            ring.mb, targetRingUpper, Time.deltaTime * lerpSpeed);

        // Pinky
        pinky.lb = Mathf.Lerp(
            pinky.lb, targetPinkyLower, Time.deltaTime * lerpSpeed);

        pinky.mb = Mathf.Lerp(
            pinky.mb, targetPinkyUpper, Time.deltaTime * lerpSpeed);
    }

    void OnApplicationQuit()
    {
        if (serialPort.IsOpen)
            serialPort.Close();
    }
}
