#include "MyAssignmentLog.h"
#include "Modules/ModuleManager.h"

DEFINE_LOG_CATEGORY(LogMyAssignmentModule);

void FMyAssignmentLog::StartupModule()
{
	UE_LOG(LogMyAssignmentModule, Warning, TEXT("MyAssignmentLog is Start"));
}

void FMyAssignmentLog::ShutdownModule() {}

IMPLEMENT_MODULE(FMyAssignmentLog, MyAssignmentLog);