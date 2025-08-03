# MathDino

MathDino is a **running action learning game** designed to help children with **dyscalculia** (mathematical learning disability). It combines a fun running gameplay with math quizzes, allowing children to learn math concepts naturally and overcome math anxiety. The project integrates **Firebase-based user data management**, **game result analytics**, and **AI feedback generation (Google Gemini)**.

---

## Key Features

* **Running Action Gameplay**: Move the character left or right to choose the correct answer while continuously running forward.
* **Math Quiz Learning**: Provides problems from three categories (Verbal, Practical, Arithmetic) and adjusts time rewards or penalties based on answers.
* **User Accounts & Data**: Supports Firebase Auth login/signup and stores user settings & results in Firestore.
* **Game Result Analysis**: Displays performance trends and average accuracy with visual graphs.
* **AI Personalized Feedback**: Uses Google Gemini API to generate concise advice within 50 characters.
* **Multilingual Support**: Supports English (US/UK), Korean, and German.

---

## Project Structure

```plaintext
Assets/Scripts
├─ Data Management
│  ├─ DataManager.cs          // Handles user info, quiz logs, language settings
│  ├─ FirestoreUploader.cs    // Uploads game results to Firestore
│  ├─ FirestoreQuizLoader.cs  // Loads quiz data based on language and level
│
├─ Authentication / Account
│  ├─ AuthManager.cs          // Email and guest login
│  ├─ SignUpManager.cs        // Handles new user registration
│
├─ Gameplay
│  ├─ GameManager.cs          // Game over handling, result collection
│  ├─ TimeManager.cs          // Time limit management
│  ├─ PlayerController.cs     // Character movement and animation
│  ├─ MapChunkSpawner.cs      // Dynamic map chunk spawning
│  ├─ QuizSystem.cs           // Quiz presentation and answer validation
│  ├─ QuizOptionCollider.cs   // Detects correct/incorrect option collisions
│  ├─ QuizData.cs             // Quiz data model
│
├─ UI / Scene Management
│  ├─ MainMenuManager.cs      // Main menu control
│  ├─ OptionsController.cs    // Settings (language, audio, logout)
│  ├─ PauseManager.cs         // Pause and resume handling
│  ├─ CountdownManager.cs     // Countdown before gameplay
│  ├─ ResultPanelManager.cs   // Result screen with Gemini API integration
│
├─ Analytics / Visualization
│  ├─ AnalysisSceneLoader.cs  // Loads recent results from Firestore
│  ├─ AnalysisManager.cs      // Displays performance graphs and improvement rate
│
├─ Audio
│  ├─ BGMManager.cs           // Background music and game over effects
│  ├─ SFXManager.cs           // Sound effect playback
│
├─ Miscellaneous
│  ├─ CameraFollow.cs         // Camera tracking logic
│  ├─ WarningLightBlink.cs    // Visual warning light blinking effect
│  ├─ GeminiRequester.cs      // Google Gemini API integration for advice
│
└─ Model
   ├─ GameResultData.cs       // Firestore serializable game result data
```

---

## Architecture Diagram

```plaintext
┌──────────────┐
│  AuthManager │───▶ Firebase Auth ──▶ Firestore(Users)
│ SignUpManager│
└─────┬────────┘
      │
      ▼
┌──────────────┐
│  DataManager │───▶ Maintains user level, language, quiz statistics
└─────┬────────┘
      │
      ▼
┌──────────────┐    ┌─────────────────────┐
│ FirestoreQuiz │───▶ Firestore(Quizzes)  │
│    Loader     │    └─────────────────────┘
└─────┬────────┘
      ▼
┌──────────────┐
│  QuizSystem  │────▶ QuizOptionCollider ─▶ Player collision detection
└─────┬────────┘
      │ Answer results
      ▼
┌──────────────┐
│  TimeManager │ (time reward/penalty)
└─────┬────────┘
      ▼
┌──────────────┐
│ GameManager  │───▶ GameOver + ResultPanelManager
└─────┬────────┘
      ▼
┌──────────────┐
│ResultPanelMgr│───▶ GeminiRequester (AI advice)
│              │───▶ FirestoreUploader (result storage)
└─────┬────────┘
      ▼
┌──────────────┐
│ AnalysisScene│───▶ AnalysisManager (performance graph)
└──────────────┘
```

---

## Script Overview

### Data Management

* **DataManager.cs**: Manages user ID, language, level, quiz result aggregation, and game duration.
* **FirestoreUploader.cs**: Uploads `GameResultData` to Firestore.
* **FirestoreQuizLoader.cs**: Retrieves quizzes based on user language and level distribution.

### Authentication / Account

* **AuthManager.cs**: Handles login (email/password & guest).
* **SignUpManager.cs**: Handles user registration and Firestore user document creation.

### Gameplay

* **GameManager.cs**: Handles game over sequence and stores results.
* **TimeManager.cs**: Manages time limit and updates UI.
* **PlayerController.cs**: Controls player movement and animations.
* **MapChunkSpawner.cs**: Spawns endless runner-style map chunks.
* **QuizSystem.cs**: Displays quizzes, checks answers, and adjusts time.
* **QuizOptionCollider.cs**: Detects collisions with answer objects.
* **QuizData.cs**: Data model for quiz content.

### UI / Scene Management

* **MainMenuManager.cs**: Handles main menu navigation.
* **OptionsController.cs**: Manages language settings, volume, and logout.
* **PauseManager.cs**: Handles pause/resume logic.
* **CountdownManager.cs**: Displays pre-game countdown.
* **ResultPanelManager.cs**: Displays result screen and retrieves AI feedback.

### Analytics / Visualization

* **AnalysisSceneLoader.cs**: Fetches recent game results from Firestore.
* **AnalysisManager.cs**: Displays performance graphs and calculates improvement rate.

### Audio

* **BGMManager.cs**: Plays background music and game over sounds.
* **SFXManager.cs**: Plays click/correct/wrong sound effects.

### Miscellaneous

* **CameraFollow\.cs**: Keeps the camera focused on the player.
* **WarningLightBlink.cs**: Simple warning light blink effect.
* **GeminiRequester.cs**: Requests feedback from Google Gemini API.

### Model

* **GameResultData.cs**: Serializable game result data structure for Firestore.

---

## Installation & Execution

1. **Unity Version**: 6000.1.9f1 (recommended)
2. **Firebase Setup**:

   * Create a Firebase project
   * Add `google-services.json` (Android) or `GoogleService-Info.plist` (iOS)
   * Enable Authentication & Firestore
3. **Dependencies**:

   * Unity Localization package
   * Firebase Unity SDK
4. **Build**:

   * Target Android or iOS
   * Build & deploy, then log in or use guest mode to start the game.

---

## License

This project is licensed under the [MIT License](LICENSE).
