namespace PlcGenerator.Api.Services;

public class GenerationRequest
{
    public string NaturalLanguagePrompt { get; set; } = string.Empty;
    public string BlockName { get; set; } = "GeneratedBlock";
    public List<VariableHint> Variables { get; set; } = new();
}

public class VariableHint
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = "BOOL"; // BOOL, INT, REAL, TIME, etc.
    public string Direction { get; set; } = "VAR"; // VAR_INPUT, VAR_OUTPUT, VAR
}

public interface IGeneratorService
{
    string GenerateStructuredText(GenerationRequest request);
}

public class GeneratorService : IGeneratorService
{
    // Pattern matching engine for NLP -> ST template mapping
    private readonly Dictionary<string, Func<GenerationRequest, string>> _patterns = new(StringComparer.OrdinalIgnoreCase);

    public GeneratorService()
    {
        RegisterPatterns();
    }

    private void RegisterPatterns()
    {
        _patterns["timer"] = req => GenerateTimerBlock(req);
        _patterns["TON"] = req => GenerateTimerBlock(req);
        _patterns["counter"] = req => GenerateCounterBlock(req);
        _patterns["CTU"] = req => GenerateCounterBlock(req);
        _patterns["conveyor"] = req => GenerateConveyorBlock(req);
        _patterns["motor"] = req => GenerateMotorBlock(req);
        _patterns["pump"] = req => GenerateMotorBlock(req);
        _patterns["alarm"] = req => GenerateAlarmBlock(req);
        _patterns["pid"] = req => GeneratePidBlock(req);
        _patterns["temperatura"] = req => GeneratePidBlock(req);
        _patterns["temperature"] = req => GeneratePidBlock(req);
        _patterns["default"] = req => GenerateGenericBlock(req);
    }

    public string GenerateStructuredText(GenerationRequest request)
    {
        var prompt = request.NaturalLanguagePrompt.ToLower();
        foreach (var pattern in _patterns)
        {
            if (pattern.Key != "default" && prompt.Contains(pattern.Key.ToLower()))
                return pattern.Value(request);
        }
        return _patterns["default"](request);
    }

    private string BuildVarSection(GenerationRequest req)
    {
        if (!req.Variables.Any())
            return "VAR\n    // Add your variables here\nEND_VAR";

        var inputs = req.Variables.Where(v => v.Direction == "VAR_INPUT").ToList();
        var outputs = req.Variables.Where(v => v.Direction == "VAR_OUTPUT").ToList();
        var locals = req.Variables.Where(v => v.Direction == "VAR").ToList();

        var sb = new System.Text.StringBuilder();
        if (inputs.Any())
        {
            sb.AppendLine("VAR_INPUT");
            foreach (var v in inputs) sb.AppendLine($"    {v.Name} : {v.DataType};");
            sb.AppendLine("END_VAR");
        }
        if (outputs.Any())
        {
            sb.AppendLine("VAR_OUTPUT");
            foreach (var v in outputs) sb.AppendLine($"    {v.Name} : {v.DataType};");
            sb.AppendLine("END_VAR");
        }
        if (locals.Any())
        {
            sb.AppendLine("VAR");
            foreach (var v in locals) sb.AppendLine($"    {v.Name} : {v.DataType};");
            sb.AppendLine("END_VAR");
        }
        return sb.ToString().TrimEnd();
    }

    private string GenerateTimerBlock(GenerationRequest req) => $@"FUNCTION_BLOCK {req.BlockName}
VAR_INPUT
    Enable : BOOL;
    PresetTime : TIME;
END_VAR
VAR_OUTPUT
    Done : BOOL;
    ElapsedTime : TIME;
END_VAR
VAR
    Timer : TON;
END_VAR

(* Timer control logic - Generated from: {req.NaturalLanguagePrompt} *)
Timer(IN := Enable, PT := PresetTime);
Done := Timer.Q;
ElapsedTime := Timer.ET;

END_FUNCTION_BLOCK";

    private string GenerateCounterBlock(GenerationRequest req) => $@"FUNCTION_BLOCK {req.BlockName}
VAR_INPUT
    CountUp : BOOL;
    Reset : BOOL;
    PresetValue : INT;
END_VAR
VAR_OUTPUT
    Done : BOOL;
    CurrentCount : INT;
END_VAR
VAR
    Counter : CTU;
END_VAR

(* Counter logic - Generated from: {req.NaturalLanguagePrompt} *)
Counter(CU := CountUp, R := Reset, PV := PresetValue);
Done := Counter.Q;
CurrentCount := Counter.CV;

END_FUNCTION_BLOCK";

    private string GenerateConveyorBlock(GenerationRequest req) => $@"FUNCTION_BLOCK {req.BlockName}
VAR_INPUT
    StartCmd : BOOL;
    StopCmd : BOOL;
    EmergencyStop : BOOL;
    SensorStart : BOOL;
    SensorEnd : BOOL;
END_VAR
VAR_OUTPUT
    ConveyorRunning : BOOL;
    Fault : BOOL;
    PieceDetected : BOOL;
END_VAR
VAR
    RunLatch : BOOL;
    DelayTimer : TON;
END_VAR

(* Conveyor belt control - Generated from: {req.NaturalLanguagePrompt} *)
IF EmergencyStop THEN
    RunLatch := FALSE;
    Fault := TRUE;
ELSIF StartCmd AND NOT StopCmd THEN
    RunLatch := TRUE;
    Fault := FALSE;
ELSIF StopCmd THEN
    RunLatch := FALSE;
END_IF;

ConveyorRunning := RunLatch;
PieceDetected := SensorStart AND NOT SensorEnd;

DelayTimer(IN := ConveyorRunning, PT := T#500MS);

END_FUNCTION_BLOCK";

    private string GenerateMotorBlock(GenerationRequest req) => $@"FUNCTION_BLOCK {req.BlockName}
VAR_INPUT
    StartCmd : BOOL;
    StopCmd : BOOL;
    Overload : BOOL;
    SpeedSetpoint : REAL;
END_VAR
VAR_OUTPUT
    MotorRun : BOOL;
    Fault : BOOL;
    ActualSpeed : REAL;
END_VAR
VAR
    RunLatch : BOOL;
    StartDelay : TON;
END_VAR

(* Motor control logic - Generated from: {req.NaturalLanguagePrompt} *)
IF Overload THEN
    RunLatch := FALSE;
    Fault := TRUE;
ELSIF StartCmd AND NOT StopCmd AND NOT Fault THEN
    RunLatch := TRUE;
ELSIF StopCmd THEN
    RunLatch := FALSE;
END_IF;

StartDelay(IN := RunLatch, PT := T#1S);
MotorRun := StartDelay.Q;
ActualSpeed := SEL(MotorRun, 0.0, SpeedSetpoint);

END_FUNCTION_BLOCK";

    private string GenerateAlarmBlock(GenerationRequest req) => $@"FUNCTION_BLOCK {req.BlockName}
VAR_INPUT
    AlarmCondition : BOOL;
    Acknowledge : BOOL;
    AlarmLimit : REAL;
    ProcessValue : REAL;
END_VAR
VAR_OUTPUT
    AlarmActive : BOOL;
    AlarmAcknowledged : BOOL;
    AlarmCount : INT;
END_VAR
VAR
    AlarmLatch : BOOL;
    AckEdge : R_TRIG;
    AlarmEdge : R_TRIG;
END_VAR

(* Alarm management logic - Generated from: {req.NaturalLanguagePrompt} *)
AlarmEdge(CLK := AlarmCondition OR (ProcessValue > AlarmLimit));
AckEdge(CLK := Acknowledge);

IF AlarmEdge.Q THEN
    AlarmLatch := TRUE;
    AlarmCount := AlarmCount + 1;
END_IF;

IF AckEdge.Q AND AlarmLatch THEN
    AlarmAcknowledged := TRUE;
ELSIF NOT AlarmCondition THEN
    AlarmLatch := FALSE;
    AlarmAcknowledged := FALSE;
END_IF;

AlarmActive := AlarmLatch AND NOT AlarmAcknowledged;

END_FUNCTION_BLOCK";

    private string GeneratePidBlock(GenerationRequest req) => $@"FUNCTION_BLOCK {req.BlockName}
VAR_INPUT
    Enable : BOOL;
    Setpoint : REAL;
    ProcessValue : REAL;
    Kp : REAL;
    Ki : REAL;
    Kd : REAL;
    OutputMin : REAL;
    OutputMax : REAL;
END_VAR
VAR_OUTPUT
    ControlOutput : REAL;
    Error : REAL;
END_VAR
VAR
    Integral : REAL;
    PrevError : REAL;
    Derivative : REAL;
    CycleTime : REAL := 0.1; // 100ms cycle
END_VAR

(* PID Controller - Generated from: {req.NaturalLanguagePrompt} *)
IF Enable THEN
    Error := Setpoint - ProcessValue;
    Integral := Integral + (Error * CycleTime);
    Derivative := (Error - PrevError) / CycleTime;
    ControlOutput := (Kp * Error) + (Ki * Integral) + (Kd * Derivative);
    ControlOutput := MAX(OutputMin, MIN(OutputMax, ControlOutput));
    PrevError := Error;
ELSE
    ControlOutput := 0.0;
    Integral := 0.0;
    PrevError := 0.0;
END_IF;

END_FUNCTION_BLOCK";

    private string GenerateGenericBlock(GenerationRequest req) => $@"FUNCTION_BLOCK {req.BlockName}
{BuildVarSection(req)}

(* Logic generated from: {req.NaturalLanguagePrompt} *)
(* TODO: Implement specific control logic here *)

END_FUNCTION_BLOCK";
}
