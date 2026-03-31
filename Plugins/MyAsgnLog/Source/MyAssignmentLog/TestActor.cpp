#include "TestActor.h"
#include "MyAssignmentLog.h"

// Sets default values
ATestActor::ATestActor()
{
 	// Set this actor to call Tick() every frame.  You can turn this off to improve performance if you don't need it.
	PrimaryActorTick.bCanEverTick = false;
}

// Called when the game starts or when spawned
void ATestActor::BeginPlay()
{
	Super::BeginPlay();
	
	UE_LOG(LogMyAssignmentModule, Display, TEXT("Actor call MyAssignmentLog Module!"));
	
}
