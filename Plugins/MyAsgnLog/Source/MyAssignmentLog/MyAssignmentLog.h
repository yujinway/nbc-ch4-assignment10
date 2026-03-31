#pragma once

#include "CoreMinimal.h"
#include "Modules/ModuleManager.h"

MYASSIGNMENTLOG_API DECLARE_LOG_CATEGORY_EXTERN(LogMyAssignmentModule, Log, All);

class FMyAssignmentLog : public IModuleInterface
{
public:
	virtual void StartupModule() override;
	virtual void ShutdownModule() override;
};