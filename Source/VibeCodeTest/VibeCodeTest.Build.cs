// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class VibeCodeTest : ModuleRules
{
	public VibeCodeTest(ReadOnlyTargetRules Target) : base(Target)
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
			"VibeCodeTest",
			"VibeCodeTest/Variant_Platforming",
			"VibeCodeTest/Variant_Platforming/Animation",
			"VibeCodeTest/Variant_Combat",
			"VibeCodeTest/Variant_Combat/AI",
			"VibeCodeTest/Variant_Combat/Animation",
			"VibeCodeTest/Variant_Combat/Gameplay",
			"VibeCodeTest/Variant_Combat/Interfaces",
			"VibeCodeTest/Variant_Combat/UI",
			"VibeCodeTest/Variant_SideScrolling",
			"VibeCodeTest/Variant_SideScrolling/AI",
			"VibeCodeTest/Variant_SideScrolling/Gameplay",
			"VibeCodeTest/Variant_SideScrolling/Interfaces",
			"VibeCodeTest/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
