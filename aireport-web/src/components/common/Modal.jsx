import React, { useEffect } from 'react';
import './Modal.css';
import Button from './Button';

/**
 * Common Modal Component
 */
export default function Modal({
    isOpen,
    onClose,
    title,
    children,
    footer,
    width,
    style
}) {
    useEffect(() => {
        if (isOpen) {
            document.body.style.overflow = 'hidden';
        } else {
            document.body.style.overflow = '';
        }
        return () => {
            document.body.style.overflow = '';
        };
    }, [isOpen]);

    if (!isOpen) return null;

    return (
        <div className="modal-overlay" onClick={onClose}>
            <div
                className="modal-container"
                onClick={e => e.stopPropagation()}
                style={{ width, ...style }}
            >
                <div className="modal-header">
                    <h3 className="modal-title">{title}</h3>
                    <button className="modal-close" onClick={onClose}>×</button>
                </div>

                <div className="modal-body">
                    {children}
                </div>

                {footer !== null && (
                    <div className="modal-footer">
                        {footer ? footer : (
                            <Button onClick={onClose}>Close</Button>
                        )}
                    </div>
                )}
            </div>
        </div>
    );
}
