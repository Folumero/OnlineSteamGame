// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Dc_Multijugador : ModuleRules
{
	public Dc_Multijugador(ReadOnlyTargetRules Target) : base(Target)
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
			"Dc_Multijugador",
			"Dc_Multijugador/Variant_Platforming",
			"Dc_Multijugador/Variant_Platforming/Animation",
			"Dc_Multijugador/Variant_Combat",
			"Dc_Multijugador/Variant_Combat/AI",
			"Dc_Multijugador/Variant_Combat/Animation",
			"Dc_Multijugador/Variant_Combat/Gameplay",
			"Dc_Multijugador/Variant_Combat/Interfaces",
			"Dc_Multijugador/Variant_Combat/UI",
			"Dc_Multijugador/Variant_SideScrolling",
			"Dc_Multijugador/Variant_SideScrolling/AI",
			"Dc_Multijugador/Variant_SideScrolling/Gameplay",
			"Dc_Multijugador/Variant_SideScrolling/Interfaces",
			"Dc_Multijugador/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
