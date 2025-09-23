# Seoul Zombie Portfolio (서울 좀비 포트폴리오ver)
## 작업 기간 : 2023.03 ~ 2024.01
> ⚠️ **참고사항**: 이 저장소는 포트폴리오 목적으로 **코드만** 포함되어 있습니다.
> 게임 플레이 영상은 [여기서 확인하세요](https://www.youtube.com/watch?v=5vo2NKlsClM)
## 🎮 프로젝트 개요



### 주요 특징
- **성능**: Object Pooling, 메모리 관리, async/await
- **확장성**: ScriptableObject 기반, BGDatabase(Addressable Asset) 게임 컨텐츠 정보 관리
- **디자인 패턴**: Observer, Command, Factory, Service Locator

### 기술 스택
- **엔진**: Unity 2022.3.31f1 (LTS)
- **언어**: C# 11.0
- **플랫폼**: Android, iOS
- **네트워킹**: Photon, PlayFab
- **분석**: Firebase Analytics
- **광고**: Google Mobile Ads

## 👨‍💻 개발 참여 내용

### 이 프로젝트에서 담당한 주요 업무 영역:
- 🔧 시스템 설계
- 🎨 UI/UX 구현
- 💻 클라이언트 개발
- 🚀 플랫폼 개발
- 📋 게임 전체 기획

## 🏗️ 시스템 아키텍처

### 전체 시스템 구조

```
Seoul Zombie Portfolio - Modern Unity Architecture
┌─────────────────────────────────────────────────────────────────┐
│                    📱 Presentation Layer                        │
├─────────────────────────────────────────────────────────────────┤
│ 🎨 UI Systems              │ 🎮 Gameplay Systems               │
│ ├── UI/Buttons/            │ ├── Gameplay/Combat/              │
│ ├── UI/Popups/             │ ├── Gameplay/Items/               │
│ └── UI/Components/         │ ├── Gameplay/Effects/             │
│                            │ └── Gameplay/Summoning/           │
├─────────────────────────────┼─────────────────────────────────────┤
│                    ⚙️ Core Systems Layer                       │
├─────────────────────────────────────────────────────────────────┤
│ 🏛️ Architecture Patterns   │ 📊 Data Management               │
│ ├── ServiceLocator         │ ├── AddressableAssetManager      │
│ ├── GameEventManager       │ ├── AsyncDataLoader              │
│ ├── CommandManager         │ ├── ConfigManager                │
│ └── Factory Systems        │ └── Data Classes                 │
├─────────────────────────────┼─────────────────────────────────────┤
│ 🚀 Performance Systems     │ 📷 Rendering & Audio             │
│ ├── OptimizedObjectPool    │ ├── Camera Systems               │
│ ├── MemoryOptimizer        │ ├── Background/Parallax          │
│ ├── PerformanceBenchmark   │ ├── Global Lighting              │
│ └── Addressable Assets     │ └── SoundManager                 │
├─────────────────────────────────────────────────────────────────┤
│                    🌐 External Services Layer                   │
├─────────────────────────────────────────────────────────────────┤
│ ☁️ Backend Services        │ 📈 Analytics & Ads               │
│ ├── PlayFab Integration    │ ├── Firebase Analytics           │
│ ├── Photon Multiplayer     │ ├── Google Mobile Ads            │
│ └── Cloud Save System      │ └── Performance Tracking         │
└─────────────────────────────────────────────────────────────────┘
```


### 상세 시스템 구조

#### 🎮 플레이어 시스템 (분리된 컴포넌트 설계)
```
Player GameObject
├── PlayerStats.cs          # 체력/마나/레벨 관리
├── PlayerCombat.cs         # 전투 로직 (공격/스킬/피해)
├── PlayerController.cs     # 입력 처리 및 이동
├── PlayerAnimation.cs      # 멀티파트 애니메이션
├── PlayerEquipment.cs      # 장비/스킨 시스템
└── PlayerAudio.cs          # 플레이어 사운드
```

#### ⚙️ 핵심 시스템 아키텍처
```
Core Systems/
├── ServiceLocator/
│   ├── ServiceLocator.cs           # 의존성 주입 컨테이너
│   └── GameServices.cs             # 서비스 인터페이스들
├── EventSystem/
│   ├── GameEventManager.cs         # 타입 안전 이벤트 시스템
│   ├── UnityEventSystem.cs         # Inspector 연동 이벤트
│   ├── PlayerEvents.cs             # 플레이어 이벤트 정의
│   └── EquipmentEvents.cs          # 장비 이벤트 정의
├── Commands/
│   ├── CommandManager.cs           # 명령 패턴 매니저
│   ├── PlayerCommands.cs           # 플레이어 명령들
│   └── ICommand.cs                 # 명령 인터페이스
├── Factory/
│   ├── MonsterFactory.cs           # 몬스터 생성 팩토리
│   ├── ProjectileFactory.cs        # 투사체 생성 팩토리
│   └── EffectFactory.cs            # 이펙트 생성 팩토리
└── Config/
    ├── ConfigManager.cs            # 설정 관리자
    ├── GameConfig.cs               # 게임 설정 SO
    └── PlayerConfig.cs             # 플레이어 설정 SO
```

#### 🚀 성능 최적화 시스템
```
Performance Systems/
├── Pooling/
│   ├── OptimizedObjectPool.cs      # 제네릭 오브젝트 풀
│   ├── PoolManager.cs              # 풀 매니저
│   └── IPoolable.cs                # 풀링 인터페이스
├── Memory/
│   ├── MemoryOptimizer.cs          # GC 최적화 + 캐싱
│   ├── TextureCache.cs             # 텍스처 LRU 캐시
│   └── MeshOptimizer.cs            # 메시 최적화
├── Addressables/
│   └── AddressableAssetManager.cs  # 동적 에셋 로딩
├── Async/
│   └── AsyncDataLoader.cs          # 비동기 데이터 로딩
└── Performance/
    └── PerformanceBenchmark.cs     # 실시간 성능 측정
```

#### 📊 데이터 아키텍처
```
Data Layer/
├── Player Data
│   ├── PlayerStats (HP, MP, Level)
│   ├── Inventory (Items, Equipment)
│   ├── Progress (Maps, Achievements)
│   └── Settings (Audio, Graphics)
├── Game Configuration
│   ├── ScriptableObject Configs
│   ├── Addressable Asset Catalogs
│   └── Localization Tables
└── External APIs
    ├── PlayFab (Cloud Save, Leaderboards)
    ├── Firebase (Analytics, Remote Config)
    └── Google Play Games (Achievements)
```

## 🎨 게임 특징

### 게임플레이
- **장르**: 좀비 방치형 RPG 게임
- **플랫폼**: Android, iOS 모바일
- **특징**: 실시간 액션 + 방치형 성장

### 핵심 시스템
- **전투**: 실시간 액션 전투, 스킬 시스템
- **성장**: 레벨업, 스탯 강화, 장비 시스템
- **수집**: 아이템 드롭, 장비 수집
- **멀티플레이**: Photon 채팅 서버

### 기술적 특징
- **다중 애니메이션**: 부위별 독립 애니메이션 (상체/하체/팔/머리)
- **장비 시스템**: 동적 애니메이터 변경, 스킨 시스템
- **성능 최적화**: Object Pooling, 메모리 관리
- **확장성**: 모듈형 아키텍처, 설정 기반 밸런스


---

*이 저장소는 포트폴리오 목적으로 **코드만** 포함되어 있습니다.*
