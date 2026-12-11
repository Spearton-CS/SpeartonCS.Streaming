### **It's just ideas, not the plans**

# *Compositing*

- # *Compositing.Sequential*

	- # *Compositing.Sequential.Memory*

- # *Compositing.Mirrored*

- # *Compositing.Directional*

---

# *Infinite*

- # *Infinite.Fixed*

- # *Infinite.Dynamic*

---

# *Wrapping*

- # *Wrapping.Ignoring*

	- ## IgnoreReadStream
	- ## IgnoreWriteStream
	- ## IgnoreSeekStream, IgnorePosStream
	- ## IgnoreLengthStream
	- ## IgnoreCopyStream
	- ## IgnoreGenericStream (every Ignore in [Flags] enum mutable setting)
	- ## IgnoreAllStream

- # *Wrapping.Restricting*

	- ## RestrictReadStream
	- ## RestrictWriteStream
	- ## RestrictSeekStream, RestrictPosStream
	- ## RestrictLengthStream
	- ## RestrictCopyStream
	- ## RestrictGenericStream (every Restrict in [Flags] enum mutable setting)
	- ## RestrictReadLimitStream
	- ## RestrictWriteLimitStream
	- ## RestrictLengthLimitStream _IDK HOW EXACTLY IT CAN LOOK, SO, PROBABLY CAN NOT BE IN 2.0.0_

- # *Wrapping.Handling*



- # *Wrapping.Mutating*