using System;
using UnityEngine;

namespace Seb.Vis.Internal
{
    /// <summary>
    /// Типы портов для модулей (входы/выходы).
    /// </summary>
    public enum InputPortType
    {
        Input,   // Входной сигнал
        Output,  // Выходной сигнал (для обратной связи)
    }

    /// <summary>
    /// Типы портов для модулей (входы/выходы).
    /// </summary>
    public enum OutputPortType
    {
        Input,   // Входной сигнал (для обратной связи)
        Output,  // Выходной сигнал
    }

    /// <summary>
    /// Базовый класс для всех модулей системы визуализации.
    /// </summary>
    public abstract class ModuleBase
    {
        protected bool _enabled = true;

        /// <summary>
        /// Вызывается каждый кадр, если модуль активен.
        /// </summary>
        public virtual void OnUpdate()
        {
            // По умолчанию ничего не делает
        }

        /// <summary>
        /// Вызывается при включении модуля.
        /// </summary>
        public virtual void OnEnable()
        {
            _enabled = true;
        }

        /// <summary>
        /// Вызывается при выключении модуля.
        /// </summary>
        public virtual void OnDisable()
        {
            _enabled = false;
        }

        /// <summary>
        /// Возвращает, активен ли модуль.
        /// </summary>
        public bool Enabled => _enabled;

        /// <summary>
        /// Включает или выключает модуль.
        /// </summary>
        public void SetEnabled(bool enabled)
        {
            if (enabled != _enabled)
            {
                _enabled = enabled;
                if (_enabled) OnEnable();
                else OnDisable();
            }
        }

        /// <summary>
        /// Сбрасывает модуль в начальное состояние.
        /// </summary>
        public virtual void Reset()
        {
            // По умолчанию ничего не делает
        }
    }

    /// <summary>
    /// Атрибут для обозначения входного порта модуля.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class Input : Attribute
    {
        public readonly string Name;

        public Input(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }

    /// <summary>
    /// Атрибут для обозначения выходного порта модуля.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class Output : Attribute
    {
        public readonly string Name;

        public Output(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }

    /// <summary>
    /// Битовая шина 8 бит для передачи данных между модулями.
    /// </summary>
    public struct InputBit8
    {
        public readonly InputPortType PortType;
        private int _value;

        public InputBit8(InputPortType portType, ref int value)
        {
            PortType = portType;
            _value = value;
        }

        /// <summary>
        /// Получает значение шины (0-255).
        /// </summary>
        public byte Value => (byte)(_value & 0xFF);

        /// <summary>
        /// Устанавливает значение шины.
        /// </summary>
        public void SetValue(byte value)
        {
            _value = (_value & ~0xFF) | value;
        }

        /// <summary>
        /// Сбрасывает значение в 0.
        /// </summary>
        public void Reset()
        {
            _value &= ~0xFF;
        }
    }

    /// <summary>
    /// Битовая шина 1 бит для передачи сигналов между модулями.
    /// </summary>
    public struct InputBit1
    {
        public readonly InputPortType PortType;
        private bool _value;

        public InputBit1(InputPortType portType, ref bool value)
        {
            PortType = portType;
            _value = value;
        }

        /// <summary>
        /// Получает значение шины (true/false).
        /// </summary>
        public bool Value => _value;

        /// <summary>
        /// Устанавливает значение шины.
        /// </summary>
        public void SetValue(bool value)
        {
            _value = value;
        }

        /// <summary>
        /// Сбрасывает значение в false.
        /// </summary>
        public void Reset()
        {
            _value = false;
        }
    }

    /// <summary>
    /// Выходная шина 8 бит для передачи данных между модулями.
    /// </summary>
    public struct OutputBit8
    {
        public readonly OutputPortType PortType;
        private int _value;

        public OutputBit8(OutputPortType portType, ref int value)
        {
            PortType = portType;
            _value = value;
        }

        /// <summary>
        /// Получает значение шины (0-255).
        /// </summary>
        public byte Value => (byte)(_value & 0xFF);

        /// <summary>
        /// Устанавливает значение шины.
        /// </summary>
        public void SetValue(byte value)
        {
            _value = (_value & ~0xFF) | value;
        }

        /// <summary>
        /// Сбрасывает значение в 0.
        /// </summary>
        public void Reset()
        {
            _value &= ~0xFF;
        }
    }

    /// <summary>
    /// Выходная шина 1 бит для передачи сигналов между модулями.
    /// </summary>
    public struct OutputBit1
    {
        public readonly OutputPortType PortType;
        private bool _value;

        public OutputBit1(OutputPortType portType, ref bool value)
        {
            PortType = portType;
            _value = value;
        }

        /// <summary>
        /// Получает значение шины (true/false).
        /// </summary>
        public bool Value => _value;

        /// <summary>
        /// Устанавливает значение шины.
        /// </summary>
        public void SetValue(bool value)
        {
            _value = value;
        }

        /// <summary>
        /// Сбрасывает значение в false.
        /// </summary>
        public void Reset()
        {
            _value = false;
        }
    }
}
