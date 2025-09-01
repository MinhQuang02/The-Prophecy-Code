using UnityEngine;

public class UI_Management : MonoBehaviour
{
    public int currentMenu = 1; // Variable to hold the current menu index
    // 1 = Home Menu, 2 = Profile Menu, 3 = Deck Menu, 4 = Play Menu, 5 = Shop Menu, 6 = Missions Menu, 7 = Settings Menu

    public int currentSideMenu = 1; // Variable to hold the current side menu index 

    // GameObjects for each menu
    public GameObject homeMenu;
    public GameObject profileMenu;
    public GameObject deckMenu;
    public GameObject playMenu;
    public GameObject shopMenu;
    public GameObject missionsMenu;
    public GameObject settingsMenu;

    // GameObject for each side menu
    public GameObject profileSideMenu;
    public GameObject deckSideMenu;
    public GameObject playSideMenu;
    public GameObject shopSideMenu;
    public GameObject missionsSideMenu;
    public GameObject settingsSideMenu;

    // Side Menu for Profile Menu
    public GameObject profileSideMenu1;
    public GameObject profileSideMenu2;
    public GameObject profileSideMenu3;
    public GameObject profileSideMenu4;

    // Side Menu for Deck Menu
    public GameObject deckSideMenu1;
    public GameObject deckSideMenu2;
    public GameObject deckSideMenu3;
    public GameObject deckSideMenu4;

    // Side Menu for Play Menu
    public GameObject playSideMenu1;
    public GameObject playSideMenu2;
    public GameObject playSideMenu3;
    public GameObject playSideMenu4;

    // Side Menu for Shop Menu
    public GameObject shopSideMenu1;
    public GameObject shopSideMenu2;
    public GameObject shopSideMenu3;
    public GameObject shopSideMenu4;

    // Side Menu for Missions Menu
    public GameObject missionsSideMenu1;
    public GameObject missionsSideMenu2;
    public GameObject missionsSideMenu3;
    public GameObject missionsSideMenu4;

    // Side Menu for Settings Menu
    public GameObject settingsSideMenu1;
    public GameObject settingsSideMenu2;
    public GameObject settingsSideMenu3;
    public GameObject settingsSideMenu4;

    // Pressed Image
    public GameObject pressedImage;

    public GameObject mini_monster_menu;
    public GameObject mini_spell_menu;
    public GameObject mini_item_menu;

    public GameObject mini_monster_shop;
    public GameObject mini_spell_shop;
    public GameObject mini_item_shop;

    public GameObject mini_notification;
    public GameObject mini_shop;
    public GameObject mini_shop_random;

    public void returnWhenToTheMini()
    {
        mini_monster_menu.transform.localPosition = new Vector3(0, 6117, mini_monster_menu.transform.localPosition.z);
        mini_spell_menu.transform.localPosition = new Vector3(0, 4568, mini_spell_menu.transform.localPosition.z);
        mini_item_menu.transform.localPosition = new Vector3(0, 3180, mini_item_menu.transform.localPosition.z);

        mini_monster_shop.transform.localPosition = new Vector3(-2800, 6117, mini_monster_shop.transform.localPosition.z);
        mini_spell_shop.transform.localPosition = new Vector3(-2800, 4568, mini_spell_shop.transform.localPosition.z);
        mini_item_shop.transform.localPosition = new Vector3(-2800, 3180, mini_item_shop.transform.localPosition.z);

        mini_notification.transform.localPosition = new Vector3(-5600, 6117, mini_notification.transform.localPosition.z);
        mini_shop.transform.localPosition = new Vector3(-5600, 4568, mini_shop.transform.localPosition.z);
        mini_shop_random.transform.localPosition = new Vector3(-5600, 3180, mini_shop_random.transform.localPosition.z);
    }

    public void returnCurrentMenuToFirstPositionAndSetNewCurrentMenu(int newMenu)
    {
        switch (currentMenu) {
            case 1:
                // Logic for Home Menu : Change x position to -2500
                homeMenu.transform.localPosition = new Vector3(-2500, homeMenu.transform.localPosition.y, homeMenu.transform.localPosition.z);
                break;
            case 2:
                // Change x position of Profile Side Menu 1 to -268.1975
                profileSideMenu1.transform.localPosition = new Vector3(-268.1975f, profileSideMenu1.transform.localPosition.y, profileSideMenu1.transform.localPosition.z);

                if (currentSideMenu == 2)
                { 
                    // Change x position of Profile Side Menu 2 to 1993
                    profileSideMenu2.transform.localPosition = new Vector3(1993, profileSideMenu2.transform.localPosition.y, profileSideMenu2.transform.localPosition.z);
                }
                else if (currentSideMenu == 3)
                {
                    // Change x position of Profile Side Menu 3 to 4204
                    profileSideMenu3.transform.localPosition = new Vector3(4204, profileSideMenu3.transform.localPosition.y, profileSideMenu3.transform.localPosition.z);
                }
                else if (currentSideMenu == 4)
                {
                    // Change x position of Profile Side Menu 4 to 6469
                    profileSideMenu4.transform.localPosition = new Vector3(6469, profileSideMenu4.transform.localPosition.y, profileSideMenu4.transform.localPosition.z);
                }

                // Logic for Profile Menu : Change y position to 4500
                profileMenu.transform.localPosition = new Vector3(profileMenu.transform.localPosition.x, 4500, profileMenu.transform.localPosition.z);

                // Change x position of Profile Side Menu to -650
                profileSideMenu.transform.localPosition = new Vector3(-650, profileSideMenu.transform.localPosition.y, profileSideMenu.transform.localPosition.z);
                break;
            case 3:
                // Change x position of Deck Side Menu 1 to -268.1975
                deckSideMenu1.transform.localPosition = new Vector3(-268.1975f, deckSideMenu1.transform.localPosition.y, deckSideMenu1.transform.localPosition.z);

                if (currentSideMenu == 2)
                {
                    // Change x position of Deck Side Menu 2 to 1993
                    deckSideMenu2.transform.localPosition = new Vector3(1993, deckSideMenu2.transform.localPosition.y, deckSideMenu2.transform.localPosition.z);
                }
                else if (currentSideMenu == 3)
                {
                    // Change x position of Deck Side Menu 3 to 4204
                    deckSideMenu3.transform.localPosition = new Vector3(4204, deckSideMenu3.transform.localPosition.y, deckSideMenu3.transform.localPosition.z);
                }
                else if (currentSideMenu == 4)
                {
                    // Change x position of Deck Side Menu 4 to 6469
                    deckSideMenu4.transform.localPosition = new Vector3(6469, deckSideMenu4.transform.localPosition.y, deckSideMenu4.transform.localPosition.z);
                }

                // Logic for Deck Menu : Change y position to 3000
                deckMenu.transform.localPosition = new Vector3(deckMenu.transform.localPosition.x, 3000, deckMenu.transform.localPosition.z);

                // Change x position of Deck Side Menu to -550
                deckSideMenu.transform.localPosition = new Vector3(-550, deckSideMenu.transform.localPosition.y, deckSideMenu.transform.localPosition.z);
                break;
            case 4:
                // Change x position of Play Side Menu 1 to -268.1975
                playSideMenu1.transform.localPosition = new Vector3(-268.1975f, playSideMenu1.transform.localPosition.y, playSideMenu1.transform.localPosition.z);

                if (currentSideMenu == 2)
                {
                    // Change x position of Play Side Menu 2 to 1993
                    playSideMenu2.transform.localPosition = new Vector3(1993, playSideMenu2.transform.localPosition.y, playSideMenu2.transform.localPosition.z);
                }
                else if (currentSideMenu == 3)
                {
                    // Change x position of Play Side Menu 3 to 4204
                    playSideMenu3.transform.localPosition = new Vector3(4204, playSideMenu3.transform.localPosition.y, playSideMenu3.transform.localPosition.z);
                }
                else if (currentSideMenu == 4)
                {
                    // Change x position of Play Side Menu 4 to 6469
                    playSideMenu4.transform.localPosition = new Vector3(6469, playSideMenu4.transform.localPosition.y, playSideMenu4.transform.localPosition.z);
                }

                // Logic for Play Menu : Change y position to 1500
                playMenu.transform.localPosition = new Vector3(playMenu.transform.localPosition.x, 1500, playMenu.transform.localPosition.z);

                // Change x position of Play Side Menu to -450
                playSideMenu.transform.localPosition = new Vector3(-450, playSideMenu.transform.localPosition.y, playSideMenu.transform.localPosition.z);
                break;
            case 5:
                // Change x position of Shop Side Menu 1 to -268.1975
                shopSideMenu1.transform.localPosition = new Vector3(-268.1975f, shopSideMenu1.transform.localPosition.y, shopSideMenu1.transform.localPosition.z);

                if (currentSideMenu == 2)
                {
                    // Change x position of Shop Side Menu 2 to 1993
                    shopSideMenu2.transform.localPosition = new Vector3(1993, shopSideMenu2.transform.localPosition.y, shopSideMenu2.transform.localPosition.z);
                }
                else if (currentSideMenu == 3)
                {
                    // Change x position of Shop Side Menu 3 to 4204
                    shopSideMenu3.transform.localPosition = new Vector3(4204, shopSideMenu3.transform.localPosition.y, shopSideMenu3.transform.localPosition.z);
                }
                else if (currentSideMenu == 4)
                {
                    // Change x position of Shop Side Menu 4 to 6469
                    shopSideMenu4.transform.localPosition = new Vector3(6469, shopSideMenu4.transform.localPosition.y, shopSideMenu4.transform.localPosition.z);
                }

                // Logic for Shop Menu : Change y position to -1500
                shopMenu.transform.localPosition = new Vector3(shopMenu.transform.localPosition.x, -1500, shopMenu.transform.localPosition.z);

                // Change x position of Shop Side Menu to -350
                shopSideMenu.transform.localPosition = new Vector3(-350, shopSideMenu.transform.localPosition.y, shopSideMenu.transform.localPosition.z);
                break;
            case 6:
                // Change x position of Missions Side Menu 1 to -268.1975
                missionsSideMenu1.transform.localPosition = new Vector3(-268.1975f, missionsSideMenu1.transform.localPosition.y, missionsSideMenu1.transform.localPosition.z);

                if (currentSideMenu == 2)
                {
                    // Change x position of Missions Side Menu 2 to 1993
                    missionsSideMenu2.transform.localPosition = new Vector3(1993, missionsSideMenu2.transform.localPosition.y, missionsSideMenu2.transform.localPosition.z);
                }
                else if (currentSideMenu == 3)
                {
                    // Change x position of Missions Side Menu 3 to 4204
                    missionsSideMenu3.transform.localPosition = new Vector3(4204, missionsSideMenu3.transform.localPosition.y, missionsSideMenu3.transform.localPosition.z);
                }
                else if (currentSideMenu == 4)
                {
                    // Change x position of Missions Side Menu 4 to 6469
                    missionsSideMenu4.transform.localPosition = new Vector3(6469, missionsSideMenu4.transform.localPosition.y, missionsSideMenu4.transform.localPosition.z);
                }

                // Logic for Missions Menu : Change y position to -3000
                missionsMenu.transform.localPosition = new Vector3(missionsMenu.transform.localPosition.x, -3000, missionsMenu.transform.localPosition.z);

                // Change x position of Missions Side Menu to -250
                missionsSideMenu.transform.localPosition = new Vector3(-250, missionsSideMenu.transform.localPosition.y, missionsSideMenu.transform.localPosition.z);
                break;
            case 7:
                // Change x position of Settings Side Menu 1 to -268.1975
                settingsSideMenu1.transform.localPosition = new Vector3(-268.1975f, settingsSideMenu1.transform.localPosition.y, settingsSideMenu1.transform.localPosition.z);

                if (currentSideMenu == 2)
                {
                    // Change x position of Settings Side Menu 2 to 1993
                    settingsSideMenu2.transform.localPosition = new Vector3(1993, settingsSideMenu2.transform.localPosition.y, settingsSideMenu2.transform.localPosition.z);
                }
                else if (currentSideMenu == 3)
                {
                    // Change x position of Settings Side Menu 3 to 4204
                    settingsSideMenu3.transform.localPosition = new Vector3(4204, settingsSideMenu3.transform.localPosition.y, settingsSideMenu3.transform.localPosition.z);
                }
                else if (currentSideMenu == 4)
                {
                    // Change x position of Settings Side Menu 4 to 6469
                    settingsSideMenu4.transform.localPosition = new Vector3(6469, settingsSideMenu4.transform.localPosition.y, settingsSideMenu4.transform.localPosition.z);
                }

                // Logic for Settings Menu : Change y position to -4500
                settingsMenu.transform.localPosition = new Vector3(settingsMenu.transform.localPosition.x, -4500, settingsMenu.transform.localPosition.z);

                // Change x position of Settings Side Menu to -150
                settingsSideMenu.transform.localPosition = new Vector3(-150, settingsSideMenu.transform.localPosition.y, settingsSideMenu.transform.localPosition.z);
                break;
        }
        // Set the new current menu
        currentMenu = newMenu;

        // Reset the current side menu to 1
        currentSideMenu = 1;

        // Change the y position of the pressed image to 422.2
        pressedImage.transform.localPosition = new Vector3(pressedImage.transform.localPosition.x, 422.2f, pressedImage.transform.localPosition.z);
    }

    public void returnSideMenuAndSetNew(int newSideMenu)
    {
        if (newSideMenu == 1)
        {
            // Change the y position of the pressed image to 422.2
            pressedImage.transform.localPosition = new Vector3(pressedImage.transform.localPosition.x, 422.2f, pressedImage.transform.localPosition.z);
        }
        else if (newSideMenu == 2)
        {
            // Change the y position of the pressed image to 319.8
            pressedImage.transform.localPosition = new Vector3(pressedImage.transform.localPosition.x, 319.8f, pressedImage.transform.localPosition.z);
        }
        else if (newSideMenu == 3)
        {
            // Change the y position of the pressed image to 216.3
            pressedImage.transform.localPosition = new Vector3(pressedImage.transform.localPosition.x, 216.3f, pressedImage.transform.localPosition.z);
        }
        else if (newSideMenu == 4)
        {
            // Change the y position of the pressed image to 112.6
            pressedImage.transform.localPosition = new Vector3(pressedImage.transform.localPosition.x, 112.6f, pressedImage.transform.localPosition.z);
        }

        switch (currentMenu)
            {
                case 2:
                    if (currentSideMenu == 1)
                    {
                        // Change x position of Profile Side Menu 1 to -5000
                        profileSideMenu1.transform.localPosition = new Vector3(-5000, profileSideMenu1.transform.localPosition.y, profileSideMenu1.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 2)
                    {
                        // Change x position of Profile Side Menu 2 to 1993
                        profileSideMenu2.transform.localPosition = new Vector3(1993, profileSideMenu2.transform.localPosition.y, profileSideMenu2.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 3)
                    {
                        // Change x position of Profile Side Menu 3 to 4204
                        profileSideMenu3.transform.localPosition = new Vector3(4204, profileSideMenu3.transform.localPosition.y, profileSideMenu3.transform.localPosition.z);
                    }
                    else
                    {
                        // Change x position of Profile Side Menu 4 to 6469
                        profileSideMenu4.transform.localPosition = new Vector3(6469, profileSideMenu4.transform.localPosition.y, profileSideMenu4.transform.localPosition.z);
                    }
                    break;
                case 3:
                    if (currentSideMenu == 1)
                    {
                        // Change x position of Deck Side Menu 1 to -5000
                        deckSideMenu1.transform.localPosition = new Vector3(-5000, deckSideMenu1.transform.localPosition.y, deckSideMenu1.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 2)
                    {
                        // Change x position of Deck Side Menu 2 to 1993
                        deckSideMenu2.transform.localPosition = new Vector3(1993, deckSideMenu2.transform.localPosition.y, deckSideMenu2.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 3)
                    {
                        // Change x position of Deck Side Menu 3 to 4204
                        deckSideMenu3.transform.localPosition = new Vector3(4204, deckSideMenu3.transform.localPosition.y, deckSideMenu3.transform.localPosition.z);
                    }
                    else
                    {
                        // Change x position of Deck Side Menu 4 to 6469
                        deckSideMenu4.transform.localPosition = new Vector3(6469, deckSideMenu4.transform.localPosition.y, deckSideMenu4.transform.localPosition.z);

                    }
                    break;
                case 4:
                    if (currentSideMenu == 1)
                    {
                        // Change x position of Play Side Menu 1 to -5000
                        playSideMenu1.transform.localPosition = new Vector3(-5000, playSideMenu1.transform.localPosition.y, playSideMenu1.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 2)
                    {
                        // Change x position of Play Side Menu 2 to 1993
                        playSideMenu2.transform.localPosition = new Vector3(1993, playSideMenu2.transform.localPosition.y, playSideMenu2.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 3)
                    {
                        // Change x position of Play Side Menu 3 to 4204
                        playSideMenu3.transform.localPosition = new Vector3(4204, playSideMenu3.transform.localPosition.y, playSideMenu3.transform.localPosition.z);
                    }
                    else
                    {
                        // Change x position of Play Side Menu 4 to 6469
                        playSideMenu4.transform.localPosition = new Vector3(6469, playSideMenu4.transform.localPosition.y, playSideMenu4.transform.localPosition.z);
                    }
                    break;
                case 5:
                    if (currentSideMenu == 1)
                    {
                        // Change x position of Shop Side Menu 1 to -5000
                        shopSideMenu1.transform.localPosition = new Vector3(-5000, shopSideMenu1.transform.localPosition.y, shopSideMenu1.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 2)
                    {
                        // Change x position of Shop Side Menu 2 to 1993
                        shopSideMenu2.transform.localPosition = new Vector3(1993, shopSideMenu2.transform.localPosition.y, shopSideMenu2.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 3)
                    {
                        // Change x position of Shop Side Menu 3 to 4204
                        shopSideMenu3.transform.localPosition = new Vector3(4204, shopSideMenu3.transform.localPosition.y, shopSideMenu3.transform.localPosition.z);
                    }
                    else
                    {
                        // Change x position of Shop Side Menu 4 to 6469
                        shopSideMenu4.transform.localPosition = new Vector3(6469, shopSideMenu4.transform.localPosition.y, shopSideMenu4.transform.localPosition.z);
                    }
                    break;
                case 6:
                    if (currentSideMenu == 1)
                    {
                        // Change x position of Missions Side Menu 1 to -5000
                        missionsSideMenu1.transform.localPosition = new Vector3(-5000, missionsSideMenu1.transform.localPosition.y, missionsSideMenu1.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 2)
                    {
                        // Change x position of Missions Side Menu 2 to 1993
                        missionsSideMenu2.transform.localPosition = new Vector3(1993, missionsSideMenu2.transform.localPosition.y, missionsSideMenu2.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 3)
                    {
                        // Change x position of Missions Side Menu 3 to 4204
                        missionsSideMenu3.transform.localPosition = new Vector3(4204, missionsSideMenu3.transform.localPosition.y, missionsSideMenu3.transform.localPosition.z);
                    }
                    else
                    {
                        // Change x position of Missions Side Menu 4 to 6469
                        missionsSideMenu4.transform.localPosition = new Vector3(6469, missionsSideMenu4.transform.localPosition.y, missionsSideMenu4.transform.localPosition.z);
                    }
                    break;
                case 7:
                    if (currentSideMenu == 1)
                    {
                        // Change x position of Settings Side Menu 1 to -5000
                        settingsSideMenu1.transform.localPosition = new Vector3(-5000, settingsSideMenu1.transform.localPosition.y, settingsSideMenu1.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 2)
                    {
                        // Change x position of Settings Side Menu 2 to 1993
                        settingsSideMenu2.transform.localPosition = new Vector3(1993, settingsSideMenu2.transform.localPosition.y, settingsSideMenu2.transform.localPosition.z);
                    }
                    else if (currentSideMenu == 3)
                    {
                        // Change x position of Settings Side Menu 3 to 4204
                        settingsSideMenu3.transform.localPosition = new Vector3(4204, settingsSideMenu3.transform.localPosition.y, settingsSideMenu3.transform.localPosition.z);
                    }
                    else
                    {
                        // Change x position of Settings Side Menu 4 to 6469
                        settingsSideMenu4.transform.localPosition = new Vector3(6469, settingsSideMenu4.transform.localPosition.y, settingsSideMenu4.transform.localPosition.z);
                    }
                    break;
            }

        // Set the new current side menu
        currentSideMenu = newSideMenu;
    }

    public void ChangeMenu2(int nextButton)
    {
        switch (currentMenu)
        {
            case 2:
                if (nextButton == 1)
                {
                    // Change the x Position of Profile Side Menu 1 to -268.1975
                    profileSideMenu1.transform.localPosition = new Vector3(-268.1975f, profileSideMenu1.transform.localPosition.y, profileSideMenu1.transform.localPosition.z);
                }
                else if (nextButton == 2)
                {
                    // Change the x Position of Profile Side Menu 2 to -268.1975
                    profileSideMenu2.transform.localPosition = new Vector3(-268.1975f, profileSideMenu2.transform.localPosition.y, profileSideMenu2.transform.localPosition.z);
                }
                else if (nextButton == 3)
                {
                    // Change the x Position of Profile Side Menu 3 to -268.1975
                    profileSideMenu3.transform.localPosition = new Vector3(-268.1975f, profileSideMenu3.transform.localPosition.y, profileSideMenu3.transform.localPosition.z);
                }
                else if (nextButton == 4)
                {
                    // Change the x Position of Profile Side Menu 4 to -268.1975
                    profileSideMenu4.transform.localPosition = new Vector3(-268.1975f, profileSideMenu4.transform.localPosition.y, profileSideMenu4.transform.localPosition.z);
                }
                break;
            case 3:
                if (nextButton == 1)
                {
                    // Change the x Position of Deck Side Menu 1 to -268.1975
                    deckSideMenu1.transform.localPosition = new Vector3(-268.1975f, deckSideMenu1.transform.localPosition.y, deckSideMenu1.transform.localPosition.z);
                }
                else if (nextButton == 2)
                {
                    // Change the x Position of Deck Side Menu 2 to -268.1975
                    deckSideMenu2.transform.localPosition = new Vector3(-268.1975f, deckSideMenu2.transform.localPosition.y, deckSideMenu2.transform.localPosition.z);
                }
                else if (nextButton == 3)
                {
                    // Change the x Position of Deck Side Menu 3 to -268.1975
                    deckSideMenu3.transform.localPosition = new Vector3(-268.1975f, deckSideMenu3.transform.localPosition.y, deckSideMenu3.transform.localPosition.z);
                }
                else if (nextButton == 4)
                {
                    // Change the x Position of Deck Side Menu 4 to -268.1975
                    deckSideMenu4.transform.localPosition = new Vector3(-268.1975f, deckSideMenu4.transform.localPosition.y, deckSideMenu4.transform.localPosition.z);
                }
                break;
            case 4:
                if (nextButton == 1)
                {
                    // Change the x Position of Play Side Menu 1 to -268.1975
                    playSideMenu1.transform.localPosition = new Vector3(-268.1975f, playSideMenu1.transform.localPosition.y, playSideMenu1.transform.localPosition.z);
                }
                else if (nextButton == 2)
                {
                    // Change the x Position of Play Side Menu 2 to -268.1975
                    playSideMenu2.transform.localPosition = new Vector3(-268.1975f, playSideMenu2.transform.localPosition.y, playSideMenu2.transform.localPosition.z);
                }
                else if (nextButton == 3)
                {
                    // Change the x Position of Play Side Menu 3 to -268.1975
                    playSideMenu3.transform.localPosition = new Vector3(-268.1975f, playSideMenu3.transform.localPosition.y, playSideMenu3.transform.localPosition.z);
                }
                else if (nextButton == 4)
                {
                    // Change the x Position of Play Side Menu 4 to -268.1975
                    playSideMenu4.transform.localPosition = new Vector3(-268.1975f, playSideMenu4.transform.localPosition.y, playSideMenu4.transform.localPosition.z);
                }

                break;
            case 5:
                if (nextButton == 1)
                {
                    // Change the x Position of Shop Side Menu 1 to -268.1975
                    shopSideMenu1.transform.localPosition = new Vector3(-268.1975f, shopSideMenu1.transform.localPosition.y, shopSideMenu1.transform.localPosition.z);
                }
                else if (nextButton == 2)
                {
                    // Change the x Position of Shop Side Menu 2 to -268.1975
                    shopSideMenu2.transform.localPosition = new Vector3(-268.1975f, shopSideMenu2.transform.localPosition.y, shopSideMenu2.transform.localPosition.z);
                }
                else if (nextButton == 3)
                {
                    // Change the x Position of Shop Side Menu 3 to -268.1975
                    shopSideMenu3.transform.localPosition = new Vector3(-268.1975f, shopSideMenu3.transform.localPosition.y, shopSideMenu3.transform.localPosition.z);
                }
                else if (nextButton == 4)
                {
                    // Change the x Position of Shop Side Menu 4 to -268.1975
                    shopSideMenu4.transform.localPosition = new Vector3(-268.1975f, shopSideMenu4.transform.localPosition.y, shopSideMenu4.transform.localPosition.z);
                }

                break;
            case 6:
                if (nextButton == 1)
                {
                    // Change the x Position of Missions Side Menu 1 to -268.1975
                    missionsSideMenu1.transform.localPosition = new Vector3(-268.1975f, missionsSideMenu1.transform.localPosition.y, missionsSideMenu1.transform.localPosition.z);
                }
                else if (nextButton == 2)
                {
                    // Change the x Position of Missions Side Menu 2 to -268.1975
                    missionsSideMenu2.transform.localPosition = new Vector3(-268.1975f, missionsSideMenu2.transform.localPosition.y, missionsSideMenu2.transform.localPosition.z);
                }
                else if (nextButton == 3)
                {
                    // Change the x Position of Missions Side Menu 3 to -268.1975
                    missionsSideMenu3.transform.localPosition = new Vector3(-268.1975f, missionsSideMenu3.transform.localPosition.y, missionsSideMenu3.transform.localPosition.z);
                }
                else if (nextButton == 4)
                {
                    // Change the x Position of Missions Side Menu 4 to -268.1975
                    missionsSideMenu4.transform.localPosition = new Vector3(-268.1975f, missionsSideMenu4.transform.localPosition.y, missionsSideMenu4.transform.localPosition.z);
                }

                break;
            case 7:
                if (nextButton == 1)
                {
                    // Change the x Position of Settings Side Menu 1 to -268.1975
                    settingsSideMenu1.transform.localPosition = new Vector3(-268.1975f, settingsSideMenu1.transform.localPosition.y, settingsSideMenu1.transform.localPosition.z);
                }
                else if (nextButton == 2)
                {
                    // Change the x Position of Settings Side Menu 2 to -268.1975
                    settingsSideMenu2.transform.localPosition = new Vector3(-268.1975f, settingsSideMenu2.transform.localPosition.y, settingsSideMenu2.transform.localPosition.z);
                }
                else if (nextButton == 3)
                {
                    // Change the x Position of Settings Side Menu 3 to -268.1975
                    settingsSideMenu3.transform.localPosition = new Vector3(-268.1975f, settingsSideMenu3.transform.localPosition.y, settingsSideMenu3.transform.localPosition.z);
                }
                else if (nextButton == 4)
                {
                    // Change the x Position of Settings Side Menu 4 to -268.1975
                    settingsSideMenu4.transform.localPosition = new Vector3(-268.1975f, settingsSideMenu4.transform.localPosition.y, settingsSideMenu4.transform.localPosition.z);
                }
                break;
        }

    }
}
