# Navigation.Net

[English](#English-Version) | [한국어](#한국어-버전)

------

## English Version

### Description

Navigation.Net is a 2D navigation solution written in pure C#. 
Provides navigation mesh generation and pathfinding capabilities.

### Key Features

- **Build NavMesh:** Generates 2D navigation meshes from geometry data.
- **Obstacles:** Support for integrating obstacles within the navigation environment.
- **NavLink:** Support for links that allow agents to traverse between disconnected NavMesh areas.

### Usage

```C#
// 1. Initialize NavMesh
NavMesh mesh = new NavMesh();

// 2. Add Surface and Obstacles (List<Point>)
mesh.AddSurface(surfacePoints);
mesh.AddObstacle(obstaclePoints);

// 3. Add NavLinks
mesh.AddLink(sourcePoint, destinationPoint, cost);

// 4. Build
mesh.BuildNavMesh();

// 5. Pathfinding
var start = new Point(5, 0);
var end = new Point(5, 30);
var path = Pathfind.Run(start, end, mesh);
```

### License & Credits

This project incorporates code from [Triangle.NET](https://github.com/wo80/Triangle.NET) for mesh triangulation. Please refer to the Triangle.NET license terms for more details especially if you consider using this in commercial context.

------

## 한국어 버전

### 요약

순수 C#으로 작성된 2D 네비게이션 솔루션.
NavMesh 생성 및 길찾기 기능 제공

### 주요 기능

- **NavMesh 빌드:** 지오메트리 데이터로부터 2D 네비게이션 메시를 자동 생성
- **장애물 지원:** 네비게이션 환경 내의 장애물 처리를 지원
- **NavLink 지원:** 분리된 NavMesh 구역 간을 이동할 수 있도록 연결하는 링크 기능 지원

### 사용법

```C#
// 1. NavMesh 초기화
NavMesh mesh = new NavMesh();

// 2. 표면과 장애물 추가 (List<Point>)
mesh.AddSurface(surfacePoints);
mesh.AddObstacle(obstaclePoints);

// 3. NavLink 추가
mesh.AddLink(sourcePoint, destinationPoint, cost);

// 4. 빌드
mesh.BuildNavMesh();

// 5. 경로 탐색
var start = new Point(5, 1);
var end = new Point(5, 30);
var path = Pathfind.Run(start, end, mesh);
```

### 라이선스 & 크레딧

본 프로젝트는 메시 삼각분할을 위해 [Triangle.NET](https://github.com/wo80/Triangle.NET)의 코드를 사용합니다. 
특히 상업적인 목적으로 사용하시기 전에 Triangle.NET의 라이선스 약관을 꼭 확인해주세요.