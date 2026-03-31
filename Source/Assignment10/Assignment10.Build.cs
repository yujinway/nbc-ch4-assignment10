// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Assignment10 : ModuleRules
{
	public Assignment10(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate",
			"MyAssignmentLog"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Assignment10",
			"Assignment10/Variant_Platforming",
			"Assignment10/Variant_Platforming/Animation",
			"Assignment10/Variant_Combat",
			"Assignment10/Variant_Combat/AI",
			"Assignment10/Variant_Combat/Animation",
			"Assignment10/Variant_Combat/Gameplay",
			"Assignment10/Variant_Combat/Interfaces",
			"Assignment10/Variant_Combat/UI",
			"Assignment10/Variant_SideScrolling",
			"Assignment10/Variant_SideScrolling/AI",
			"Assignment10/Variant_SideScrolling/Gameplay",
			"Assignment10/Variant_SideScrolling/Interfaces",
			"Assignment10/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
