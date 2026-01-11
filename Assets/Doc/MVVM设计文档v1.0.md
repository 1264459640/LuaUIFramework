这份文档是专门针对 **xLua 环境下的 MVVM 架构** 进行的详细设计规格说明书。

它将作为你项目的 **核心开发准则**，规范了从“数据如何定义”到“界面如何刷新”的全部流程。你可以将其归档为 `Docs/Architecture/MVVM_Design_Spec.md`。

---

# 📐 xLua UI 框架核心设计：MVVM 架构规格说明书

| 属性 | 内容 |
| --- | --- |
| **模块** | Lua UI 业务层 |
| **版本** | v1.0 |
| **依赖** | XLua, LuaWindow(C#), BindableProperty(Lua) |
| **适用范围** | 所有业务 UI 模块 (Login, Bag, Shop, etc.) |

---

## 1. 设计理念 (Philosophy)

本框架采用 **MVVM (Model-View-ViewModel)** 模式，旨在实现 **表现层 (View)** 与 **逻辑层 (ViewModel)** 的彻底分离。

* **View (视图)**：只负责“看”和“展示”。它持有 Unity 组件引用，但不处理业务判断。
* **ViewModel (视图模型)**：只负责“算”和“存储状态”。它持有数据，但不引用任何 Unity 引擎代码 (`UnityEngine`)。
* **DataBinding (数据绑定)**：通过观察者模式，让 View 自动响应 ViewModel 的数据变化，拒绝手动编写大量 `UpdateUI()` 方法。

---

## 2. 核心组件定义 (Component Definitions)

### 2.1 Model (数据模型)

* **定义**：纯粹的数据结构，通常对应服务器下发的协议数据 (DTO) 或本地配置表数据。
* **规范**：
* 仅包含字段 (Fields)，不包含业务逻辑。
* **禁止** 引用 Unity 组件。


* **示例**：
```lua
-- UserInfo.lua
return {
    uid = 1001,
    name = "PlayerOne",
    coins = 999
}

```



### 2.2 ViewModel (视图模型)

* **定义**：UI 的“大脑”。维护 UI 的状态（如：是否加载中、按钮是否可点、显示的文本内容）。
* **职责**：
1. 持有 **BindableProperty** (可绑定属性)。
2. 持有 **C# Service** 的引用 (通过依赖注入)。
3. 处理业务逻辑 (Login, BuyItem)。
4. 处理异步流程 (cs_await)。


* **铁律**：**严禁引用 `UnityEngine` 命名空间。** (确保 VM 可独立进行单元测试)。

### 2.3 View (视图)

* **定义**：UI 的“躯壳”。
* **职责**：
1. **持有组件**：通过 `self.Login_Btn` 访问 C# 组件 (由 `LuaWindow` 自动注入)。
2. **绑定数据**：在 `Awake` 中监听 VM 的属性变化。
3. **转发事件**：将按钮点击等输入事件转发给 VM 处理。


* **规范**：View 层不应包含 `if coins < 100 then` 这样的业务判断，只负责 `text = val` 这样的赋值。

---

## 3. 基础设施：数据绑定机制 (Data Binding)

为了实现 MVVM，我们需要一个核心工具类：`BindableProperty`。请将其放置在 `Assets/Modules/Lua/Core/BindableProperty.lua.txt`。

### 3.1 核心代码实现

```lua
-- BindableProperty.lua
local BindableProperty = {}
BindableProperty.__index = BindableProperty

function BindableProperty.New(initialValue)
    local obj = {
        _value = initialValue,
        _listeners = {} -- 观察者列表
    }
    setmetatable(obj, BindableProperty)
    return obj
end

-- 获取当前值
function BindableProperty:Get()
    return self._value
end

-- 设置新值（如果值改变，则通知所有监听者）
function BindableProperty:Set(newValue)
    if self._value ~= newValue then
        self._value = newValue
        for _, callback in ipairs(self._listeners) do
            callback(newValue)
        end
    end
end

-- 绑定监听（并立即执行一次以初始化UI）
function BindableProperty:Bind(callback)
    table.insert(self._listeners, callback)
    callback(self._value) -- 立即同步当前状态
end

-- 仅监听变化，不立即执行
function BindableProperty:Listen(callback)
    table.insert(self._listeners, callback)
end

return BindableProperty

```

---

## 4. 标准开发工作流 (Standard Workflow)

以 **登录模块 (Login)** 为例，展示标准开发步骤。

### Step 1: 编写 ViewModel

文件路径：`Assets/Modules/UI/Login/LoginViewModel.lua.txt`

```lua
local BindableProperty = require("Lua.Core.BindableProperty")

local LoginViewModel = {}

-- 构造函数接收依赖 (Dependency Injection)
function LoginViewModel.New(authService)
    local vm = {}
    
    -- 【1. 定义状态】
    vm.Username = BindableProperty.New("")    -- 输入框内容
    vm.IsLoading = BindableProperty.New(false) -- 加载状态
    vm.Tips = BindableProperty.New("请登录")   -- 提示文字
    
    -- 私有服务引用
    local _authService = authService
    
    -- 【2. 定义行为】
    function vm:OnLoginClick()
        local user = vm.Username:Get()
        
        if user == "" then
            vm.Tips:Set("账号不能为空")
            return
        end
        
        vm.IsLoading:Set(true)
        vm.Tips:Set("正在连接服务器...")
        
        -- 开启 Lua 协程处理异步
        coroutine.wrap(function()
            -- 调用 C# 异步接口 (cs_await 为全局异步桥接)
            local success = cs_await(_authService:LoginAsync(user))
            
            vm.IsLoading:Set(false)
            if success then
                vm.Tips:Set("登录成功！")
                -- 可以在这里通知 View 关闭，或者跳转场景
            else
                vm.Tips:Set("登录失败，请重试")
            end
        end)()
    end
    
    return vm
end

return LoginViewModel

```

### Step 2: 编写 View

文件路径：`Assets/Modules/UI/Login/LoginView.lua.txt`

```lua
local LoginView = {}

function LoginView.Awake(self)
    -- 【1. 获取服务与创建 VM】
    -- self.GetService 由 LuaWindow(C#) 提供
    local authService = self.GetService("IAuthService")
    
    -- 加载 VM 模块并实例化
    local VMClass = require("UI.Login.LoginViewModel")
    self.vm = VMClass.New(authService)
    
    -- 【2. 数据绑定 (VM -> View)】
    
    -- 绑定输入框变化到 VM (双向绑定的前半部分)
    self.User_Input.onValueChanged:AddListener(function(val)
        self.vm.Username:Set(val)
    end)
    
    -- 绑定加载状态 -> 控制交互
    self.vm.IsLoading:Bind(function(isLoading)
        self.Login_Btn.interactable = not isLoading
        self.Loading_Img.gameObject:SetActive(isLoading)
    end)
    
    -- 绑定提示文字 -> UI显示
    self.vm.Tips:Bind(function(txt)
        self.Tips_Txt.text = txt
    end)
    
    -- 【3. 事件监听 (View -> VM)】
    self.Login_Btn.onClick:AddListener(function()
        self.vm:OnLoginClick()
    end)
end

function LoginView.OnDestroy(self)
    -- 清理引用，防止内存泄漏
    self.vm = nil
end

return LoginView

```

---

## 5. 目录与命名规范 (Conventions)

### 5.1 文件结构

```text
Modules/
└── UI/
    └── [ModuleName]/            # 模块名 (首字母大写)
        ├── [ModuleName]View.lua.txt      # 视图脚本
        └── [ModuleName]ViewModel.lua.txt # 逻辑脚本

```

### 5.2 变量命名

* **UI 组件 (LuaWindow 注入)**：后缀命名法
* `Login_Btn` (Button)
* `Title_Txt` (Text)
* `User_Input` (InputField)
* `Bg_Img` (Image)


* **VM 属性**：PascalCase (大驼峰)
* `vm.IsLoading`
* `vm.UserList`


* **VM 私有变量**：下划线开头
* `local _service`



---

## 6. 常见问题 (FAQ)

**Q: 为什么 ViewModel 不能引用 UnityEngine？**
A: 为了保持逻辑纯净。如果 VM 引用了 Unity，你就无法在不启动 Unity 编辑器的情况下测试逻辑（比如在独立的 Lua 解析器中跑测试用例）。此外，这有助于强制分离显示逻辑和业务逻辑。

**Q: 复杂的列表 (ScrollView) 怎么做 MVVM？**
A: 对于列表，ViewModel 维护一个 `BindableProperty` 的 List 数据（如 `vm.Items = Property.New({})`）。View 监听到这个 List 变化时，调用 C# 的列表复用组件（如 `LoopScrollRect`）进行刷新。

**Q: View 中可以写逻辑吗？**
A: 仅限 **纯表现逻辑**。例如：播放一个点击动画、做一个 UI 飞入效果。涉及数据修改、网络请求、场景跳转的逻辑，必须移交给 VM。