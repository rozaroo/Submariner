/////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Audiokinetic Wwise generated include file. Do not edit.
//
/////////////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __WWISE_IDS_H__
#define __WWISE_IDS_H__

#include <AK/SoundEngine/Common/AkTypes.h>

namespace AK
{
    namespace EVENTS
    {
        static const AkUniqueID FUSE_BREAK_SFX = 1054404358U;
        static const AkUniqueID PLAY_ALARM_ELECTRIC = 3219862017U;
        static const AkUniqueID PLAY_ALARM_ENGINE = 2170705154U;
        static const AkUniqueID PLAY_METAL_KEYPAD_RANDOM = 2022048240U;
        static const AkUniqueID START_BACKGROUNDSUBMARINEMFX = 3003027233U;
        static const AkUniqueID START_BLOWTORCHSFX = 1116808773U;
        static const AkUniqueID START_BUTTONPRESS = 738466431U;
        static const AkUniqueID START_CLOSING_PRESSURE_DOORSFX = 378872923U;
        static const AkUniqueID START_DRAINAGEPUMPSFX = 4238673748U;
        static const AkUniqueID START_ELECTRIC_AMBIENCE = 2986707250U;
        static const AkUniqueID START_ENERGY_DOWN = 64783453U;
        static const AkUniqueID START_ENGINE_MINIGAME_FAILED = 1459308672U;
        static const AkUniqueID START_ENGINE_MINIGAME_SUCCEEDEDSTAGE = 3907807344U;
        static const AkUniqueID START_FUSEMAKE = 3355137523U;
        static const AkUniqueID START_HULLBREACHSFX = 2571798077U;
        static const AkUniqueID START_LEVERPULLFINISHED = 2469108041U;
        static const AkUniqueID START_MOTOR_ENGINE = 149397142U;
        static const AkUniqueID START_MOTOR_ENGINE_FAIL = 684633665U;
        static const AkUniqueID START_MOTOR_ENGINE_MINIGAME_SUCCEEDED = 3037698516U;
        static const AkUniqueID START_ONMISSIONCOMPLETED = 2060351696U;
        static const AkUniqueID START_OPENING_PRESSURE_DOORSFX = 4235702204U;
        static const AkUniqueID START_PHOSPHORUSCAMERACOOLDOWN = 438413481U;
        static const AkUniqueID START_PHOSPHORUSCAMERAFLASH_EVENT = 3214537693U;
        static const AkUniqueID START_PLAYERFOOTSTEPS = 2940474702U;
        static const AkUniqueID START_SONARPINGINNER = 1735885581U;
        static const AkUniqueID START_SONARPINGOUTER = 997126444U;
        static const AkUniqueID START_SUBMARINECOLLISION = 3771492726U;
        static const AkUniqueID START_TENSIONEVENT = 1403223316U;
        static const AkUniqueID START_TUBE_REPAIR_ENGINE = 2692854921U;
        static const AkUniqueID STOP_ALARM_ELECTRIC = 2330887299U;
        static const AkUniqueID STOP_ALARM_ENGINE = 3222547124U;
        static const AkUniqueID STOP_BACKGROUNDSUBMARINEMFX = 116843463U;
        static const AkUniqueID STOP_BLOWTORCHSFX = 1982947219U;
        static const AkUniqueID STOP_DRAINAGEPUMPSFX = 860956674U;
        static const AkUniqueID STOP_ELECTRIC_AMBIENCE = 3457084944U;
        static const AkUniqueID STOP_FUSEMAKE = 880757133U;
        static const AkUniqueID STOP_HULLBREACHSFX = 3933279043U;
        static const AkUniqueID STOP_MOTOR_ENGINE = 344065456U;
        static const AkUniqueID STOP_TENSION_ONDEATH_SFX = 2708049124U;
        static const AkUniqueID STOP_TENSIONEVENT = 3884825202U;
    } // namespace EVENTS

    namespace STATES
    {
        namespace ENERGY_STATUS
        {
            static const AkUniqueID GROUP = 894977922U;

            namespace STATE
            {
                static const AkUniqueID EMPTY = 3354297748U;
                static const AkUniqueID FULL = 2510516222U;
                static const AkUniqueID LOW = 545371365U;
                static const AkUniqueID NONE = 748895195U;
            } // namespace STATE
        } // namespace ENERGY_STATUS

        namespace PLAYER_STATE
        {
            static const AkUniqueID GROUP = 4071417932U;

            namespace STATE
            {
                static const AkUniqueID ALIVE = 655265632U;
                static const AkUniqueID NONE = 748895195U;
                static const AkUniqueID STUNNED = 124361234U;
            } // namespace STATE
        } // namespace PLAYER_STATE

    } // namespace STATES

    namespace SWITCHES
    {
        namespace PLAYER_FOOTSTEPSSURFACE
        {
            static const AkUniqueID GROUP = 1044191727U;

            namespace SWITCH
            {
                static const AkUniqueID METAL = 2473969246U;
                static const AkUniqueID WATER = 2654748154U;
            } // namespace SWITCH
        } // namespace PLAYER_FOOTSTEPSSURFACE

        namespace WATER_LEVEL
        {
            static const AkUniqueID GROUP = 290589761U;

            namespace SWITCH
            {
                static const AkUniqueID HIGH = 3550808449U;
                static const AkUniqueID LOW = 545371365U;
            } // namespace SWITCH
        } // namespace WATER_LEVEL

    } // namespace SWITCHES

    namespace GAME_PARAMETERS
    {
        static const AkUniqueID GAME_MFX_SOUNDVOLUME = 1465352627U;
        static const AkUniqueID GAME_SFX_SOUNDVOLUME = 3453168921U;
        static const AkUniqueID INCREMENTALTENSION = 3138205067U;
        static const AkUniqueID SUBMARINE_COLISION_DISTANCE = 511617432U;
    } // namespace GAME_PARAMETERS

    namespace BANKS
    {
        static const AkUniqueID INIT = 1355168291U;
        static const AkUniqueID GAMEPLAY_SFX = 3401228817U;
        static const AkUniqueID MENU_SFX = 2767847388U;
    } // namespace BANKS

    namespace BUSSES
    {
        static const AkUniqueID GENERAL_MFX = 54673317U;
        static const AkUniqueID GENERAL_SFX = 322129659U;
        static const AkUniqueID MASTER_AUDIO_BUS = 3803692087U;
        static const AkUniqueID PLAYER_SFX = 817096458U;
        static const AkUniqueID SUBMARINE_MFX = 1957082925U;
        static const AkUniqueID SUBMARINE_SFX = 1690215283U;
    } // namespace BUSSES

    namespace AUX_BUSSES
    {
        static const AkUniqueID PLAYER_REVERB_AUX_SFX = 2070985102U;
        static const AkUniqueID REVERB_MUFFLED_MFX_AUX = 2315337392U;
        static const AkUniqueID SUBMARINE_REVERB_AUX_SFX = 3031736565U;
    } // namespace AUX_BUSSES

    namespace AUDIO_DEVICES
    {
        static const AkUniqueID NO_OUTPUT = 2317455096U;
        static const AkUniqueID SYSTEM = 3859886410U;
    } // namespace AUDIO_DEVICES

}// namespace AK

#endif // __WWISE_IDS_H__
