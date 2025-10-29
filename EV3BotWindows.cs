/**
 * Example export template for the standard Lego EV3 robot.
 * This is still an experimental version!
 *
 * Specify generated code format:
 * ${INFO}= Export your script via USB to the Lego EV3 robot. For more information, <a href="http://robomind.net/en/docLego.html">click here</a>.
 * ${MAIN}= public void execute()
 * ${REPEAT}=  for (int i = 0; i < ${N}; i++)
 * ${PROC_DEF}= int
 * ${FOREVER}= while(true)
 * ${SEMICOLON}= ;
 * ${BLOCK_OPEN}= {
 * ${BLOCK_CLOSE}= }
 * ${INT_DEF}= int
 * ${TRUE}= 1
 * ${FALSE}= 0
 * ${COMMENT}= //
 * ${INIT_INDENT}= 0
 * ${BOOLEAN_AS_INT_SEMANTICS} = false
 * ${VAR_USER_INPUT}=TARGET_NAME=RoboMind|Target file name|TEXT
 * ${VAR_USER_INPUT}=USR_FWD_STEPS=360|Motor steps FORWARD|INT
 * ${VAR_USER_INPUT}=USR_ROT_STEPS=535|Motor steps TURN|INT
 * ${VAR_USER_INPUT}=USR_US_NEAR=10|Object detection distance in cms|INT
 * ${VAR_USER_INPUT}=USR_LIGHT_WHITE=1900|Minimal reflectance of white|INT
 * ${VAR_USER_INPUT}=USR_LIGHT_BLACK=900|Maximal reflectance of black|INT
 * ${POST_PROCESS}=cmd /C tools\EV3\ExportScript.bat "${PATCHED_FILE_FULL}"
 * @author Ernst Bovenkamp, robomind.net
 */

using System;
using MonoBrickFirmware;
using MonoBrickFirmware.Display;
using MonoBrickFirmware.UserInput;
using MonoBrickFirmware.Movement;
using MonoBrickFirmware.Sensors;
using System.Threading;
using System.Threading.Tasks;

class MainClass
{
    public static void Main(string[] args)
    {
        ManualResetEvent terminateProgram = new ManualResetEvent(false);
        ButtonEvents buts = new ButtonEvents();
        
        buts.EscapePressed += () =>
        {
            terminateProgram.Set();
        };

        // do some initial stuff
        RoboEV3Export robo = new RoboEV3Export();
        LcdConsole.WriteLine("Starting RoboMind Program!");

        // perform generated code
        Task.Factory.StartNew(() => robo.execute());

        terminateProgram.WaitOne();
    }
}
    
class RoboEV3Export
{
    // constants
    const int ROT_STEPS = ${USR_ROT_STEPS}; // steps
    const int FWD_STEPS = ${USR_FWD_STEPS}; // steps (=degrees?)
    const int NEAR = ${USR_US_NEAR}; //cm
    const int WHITE = ${USR_LIGHT_WHITE};
    const int BLACK = ${USR_LIGHT_BLACK};
    const int SPEED = 40;
    const int WAIT = 200; // ms
    const bool SHOW_MESSAGE = true;

    // general 
    Vehicle vehicle = new Vehicle(MotorPort.OutC, MotorPort.OutB);
    WaitHandle motorWaitHandle;

    // sensors

    // Ultrasonic sensor: change if you are using an EV3 ultrasound sensor
    NXTUltraSonicSensor usSensorNXT = new NXTUltraSonicSensor(SensorPort.In4, UltraSonicMode.Centimeter);
    EV3UltrasonicSensor usSensorEV3 = null; // new EV3UltrasonicSensor(SensorPort.In4, UltraSonicMode.Centimeter);

    // Light sensor: change if you are using an EV3 light sensor
    NXTColorSensor lightSensorNXT = new NXTColorSensor(SensorPort.In1, ColorMode.Reflection);
    EV3ColorSensor lightSensorEV3 = null; // new EV3ColorSensor(SensorPort.In1, ColorMode.Color);

    // Flip-coin random number
    Random rnd = new Random();

    public void InitVehicle()
    {
        vehicle.ReverseLeft = false;
        vehicle.ReverseRight = false;
    }

    bool asBoolean(bool b)
    {
        return b;
    }

    bool asBoolean(int i)
    {
        return i != 0;
    }

    int asInt(int i)
    {
        return i;
    }

    int asInt(bool b)
    {
        return b ? 1 : 0;
    }

    // ${GENERATED_CODE}

    // RoboMind commands
    int forward(int n)
    {
        Thread.Sleep(WAIT);
        InitVehicle();
        if (SHOW_MESSAGE) LcdConsole.WriteLine("Forward({0:d})", n);
        for (int i = 0; i < n; i++)
        {
            motorWaitHandle = vehicle.Forward(SPEED, FWD_STEPS, true);
            motorWaitHandle.WaitOne();
        }
        vehicle.Off();
        return n;
    }

    int backward(int n)
    {
        Thread.Sleep(WAIT);
        InitVehicle();
        if (SHOW_MESSAGE) LcdConsole.WriteLine("Backward({0:d})", n);
        for (int i = 0; i < n; i++)
        {
            motorWaitHandle = vehicle.Backward(SPEED, FWD_STEPS, true);
            motorWaitHandle.WaitOne();
        }
        vehicle.Off();
        return n;
    }

    int right(int n)
    {
        Thread.Sleep(WAIT);
        InitVehicle();
        for (int i = 0; i < n; i++)
        {
            if (SHOW_MESSAGE) LcdConsole.WriteLine("Right({0:d})", n);
            motorWaitHandle = vehicle.SpinRight(SPEED, ROT_STEPS, true);
            motorWaitHandle.WaitOne();
        }
        vehicle.Off();
        return n;
    }

    int left(int n)
    {
        Thread.Sleep(WAIT);
        InitVehicle();
        for (int i = 0; i < n; i++)
        {
            if (SHOW_MESSAGE) LcdConsole.WriteLine("Left({0:d})", n);
            motorWaitHandle = vehicle.SpinLeft(SPEED, ROT_STEPS, true);
            motorWaitHandle.WaitOne();
        }
        vehicle.Off();
        return n;
    }

    int frontIsObstacle()
    {
        Thread.Sleep(WAIT); // time for measurement
        if (usSensorNXT != null)
        {
            return frontIsObstacleNXT();
        }
        else if (usSensorEV3 != null)
        {
            return frontIsObstacleEV3();
        }
        return 0;
    }

    int frontIsObstacleEV3()
    {
        int distance = usSensorEV3.Read();
        if (SHOW_MESSAGE) LcdConsole.WriteLine("US-distance: {0:d}", distance);
        return (distance < NEAR) ? 1 : 0;
    }

    int frontIsObstacleNXT()
    {
        float distance = usSensorNXT.ReadDistance();
        if (SHOW_MESSAGE) LcdConsole.WriteLine("US-distance: {0:f}", distance);
        return (distance < NEAR) ? 1 : 0;
    }

    int frontIsClear()
    {
        return (frontIsObstacle() != 0) ? 0 : 1;
    }

   int frontIsWhite()
    {
        Thread.Sleep(WAIT); // time for measurement
        Color colorRead = 0; //none
        int rawValue = 0; // for reflection mode

        if (lightSensorNXT != null)
        {
            colorRead = lightSensorNXT.ReadColor();
            rawValue = lightSensorNXT.ReadRaw();
        }
        else if (lightSensorEV3 != null)
        {
            colorRead = lightSensorEV3.ReadColor();
            rawValue = lightSensorEV3.ReadRaw();
        }
        // Color mode
        // if (SHOW_MESSAGE) LcdConsole.WriteLine("FrontIsWhite -> Color: {0}", colorRead.ToString());
        // return (colorRead == Color.White);

        // reflection mode
        if (SHOW_MESSAGE) LcdConsole.WriteLine("FrontIsWhite -> Raw: {0:d}", rawValue);
        return rawValue >= WHITE ? 1 : 0;
    }

    int frontIsBlack()
    {
        Thread.Sleep(WAIT); // time for measurement
        Color colorRead = 0; //none
        int rawValue = 0; // for reflection mode
        if (lightSensorNXT != null)
        {
            colorRead = lightSensorNXT.ReadColor();
            rawValue = lightSensorNXT.ReadRaw();
        }
        else if (lightSensorEV3 != null)
        {
            colorRead = lightSensorEV3.ReadColor();
            rawValue = lightSensorEV3.ReadRaw();
        }
        // Color mode
        // if (SHOW_MESSAGE) LcdConsole.WriteLine("FrontIsBlack -> Color: {0}", colorRead.ToString());
        // return (colorRead == Color.Black);

        // reflection mode
        if (SHOW_MESSAGE) LcdConsole.WriteLine("FrontIsBlack -> Raw: {0:d}", rawValue);
        return rawValue <= BLACK ? 1 : 0;
    }
      
    // Random
    int flipCoin()
    {
        return rnd.Next(0, 2);
    }

    int leftIsObstacle()
    {
        left(1);
        int b = frontIsObstacle();
        right(1);
        return b;
    }

    int leftIsBeacon()
    {
        left(1);
        int b = frontIsBeacon();
        right(1);
        return b;
    }

    int leftIsClear()
    {
        left(1);
        int b = frontIsClear();
        right(1);
        return b;
    }

    int leftIsWhite()
    {
        left(1);
        int b = frontIsWhite();
        right(1);
        return b;
    }

    int leftIsBlack()
    {
        left(1);
        int b = frontIsBlack();
        right(1);
        return b;
    }

    int rightIsObstacle()
    {
        right(1);
        int b = frontIsObstacle();
        left(1);
        return b;
    }

    int rightIsBeacon()
    {
        right(1);
        int b = frontIsBeacon();
        left(1);
        return b;
    }

    int rightIsClear()
    {
        right(1);
        int b = frontIsClear();
        left(1);
        return b;
    }

    int rightIsWhite()
    {
        right(1);
        int b = frontIsWhite();
        left(1);
        return b;
    }

    int rightIsBlack()
    {
        right(1);
        int b = frontIsBlack();
        left(1);
        return b;
    }

    // -------------------------
    // functions not implemented
    // -------------------------

    int frontIsBeacon()
    {
        return 0;  // not implemented
    }

    int north(int n)
    {
        return 0; // not implemented
    }

    int south(int n)
    {
        return 0; // not implemented
    }

    int east(int n)
    {
        return 0; // not implemented
    }

    int west(int n)
    {
        return 0; // not implemented
    }

    // Gripper
    int gripperGet()
    {
        return 0; // not implemented
    }

    int gripperPut()
    {
        return 0; // not implemented
    }

    // Painting
    int paintWhite()
    {
        return 0; // not implemented
    }

    int paintBlack()
    {
        return 0; // not implemented
    }

    int stopPainting()
    {
        return 0; // not implemented
    }
}
