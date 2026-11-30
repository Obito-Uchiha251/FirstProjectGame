// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Game1 : ModuleRules
{
	public Game1(ReadOnlyTargetRules Target) : base(Target)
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
			"Game1",
			"Game1/Variant_Platforming",
			"Game1/Variant_Platforming/Animation",
			"Game1/Variant_Combat",
			"Game1/Variant_Combat/AI",
			"Game1/Variant_Combat/Animation",
			"Game1/Variant_Combat/Gameplay",
			"Game1/Variant_Combat/Interfaces",
			"Game1/Variant_Combat/UI",
			"Game1/Variant_SideScrolling",
			"Game1/Variant_SideScrolling/AI",
			"Game1/Variant_SideScrolling/Gameplay",
			"Game1/Variant_SideScrolling/Interfaces",
			"Game1/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
