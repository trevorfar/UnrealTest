// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Test_Environment : ModuleRules
{
	public Test_Environment(ReadOnlyTargetRules Target) : base(Target)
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
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Test_Environment",
			"Test_Environment/Variant_Platforming",
			"Test_Environment/Variant_Platforming/Animation",
			"Test_Environment/Variant_Combat",
			"Test_Environment/Variant_Combat/AI",
			"Test_Environment/Variant_Combat/Animation",
			"Test_Environment/Variant_Combat/Gameplay",
			"Test_Environment/Variant_Combat/Interfaces",
			"Test_Environment/Variant_Combat/UI",
			"Test_Environment/Variant_SideScrolling",
			"Test_Environment/Variant_SideScrolling/AI",
			"Test_Environment/Variant_SideScrolling/Gameplay",
			"Test_Environment/Variant_SideScrolling/Interfaces",
			"Test_Environment/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
