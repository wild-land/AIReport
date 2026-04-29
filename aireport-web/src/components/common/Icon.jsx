import React from 'react';

/**
 * Common Icon Component
 * Wraps SVG content to ensure consistent sizing and styling.
 * 
 * @param {Object} props
 * @param {React.ReactNode} props.children - SVG path or content
 * @param {string} [props.className] - Additional classes
 * @param {number} [props.size=16] - Icon size in pixels
 * @param {string} [props.color] - Icon color (defaults to currentColor)
 */
export default function Icon({ children, className = '', size = 16, color = 'currentColor', ...props }) {
    return (
        <svg
            xmlns="http://www.w3.org/2000/svg"
            width={size}
            height={size}
            viewBox="0 0 24 24"
            fill="none"
            stroke={color}
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
            className={`icon ${className}`}
            {...props}
        >
            {children}
        </svg>
    );
}
